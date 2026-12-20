using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;


public class SetCommandTests
{
    private LogBuffer buffer;
    private ConsoleContext context;
    private SetCommand set;
    private GameObject consoleGo;
    private readonly List<GameObject> created = new();

    public class TestComponent : MonoBehaviour, ConsoleAccessible
    {
        [ConsoleMember] public int health = 100;
        [ConsoleMember("spd")] public float speed = 5f;
        [ConsoleMember] private string secret = "hidden";
        public string GetSecret() => secret;
    }

    public class OtherComponent : MonoBehaviour, ConsoleAccessible
    {
        [ConsoleMember] public int health = 50;
    }

    [SetUp]
    public void SetUp()
    {
        buffer = new LogBuffer();
        context = new ConsoleContext(
            buffer,
            new Dictionary<string, IConsoleCommand>(),
            new Dictionary<string, IConsoleValueCommand>(),
            new Dictionary<string, object>(),
            null
        );
        set = new SetCommand();
    }

    [TearDown]
    public void TearDown()
    {
        foreach (var go in created) Object.DestroyImmediate(go);
        created.Clear();
    }

    private LogEntry LastEntry()
    {
        var e = buffer.Entries;
        return e.Count > 0 ? e[e.Count - 1] : null;
    }

    private void Run(params string[] args) => set.Execute(args, context);

    [Test]
    public void Set_DictWrite_VerbatimString()
    {
        Run("x", "=", "hello");
        Assert.AreEqual("hello", context.Variables["x"]);
    }

    [Test]
    public void Set_DictWrite_Int()
    {
        Run("x", "=", "5");
        Assert.AreEqual(5, context.Variables["x"]);
    }

    [Test]
    public void Set_DictWrite_Float()
    {
        Run("x", "=", "5.5");
        Assert.AreEqual(5.5f, context.Variables["x"]);
    }

    [Test]
    public void Set_DictWrite_Bool()
    {
        Run("x", "=", "true");
        Assert.AreEqual(true, context.Variables["x"]);
    }

    [Test]
    public void Set_DictWrite_Null()
    {
        Run("x", "=", "null");
        Assert.IsTrue(context.Variables.ContainsKey("x"));
        Assert.IsNull(context.Variables["x"]);
    }

    [Test]
    public void Set_DictWrite_SpacedValue_StoresAsString()
    {
        Run("x", "=", "1", "2", "3");
        Assert.AreEqual("1 2 3", context.Variables["x"]);
    }

    [Test]
    public void Set_DictWrite_DollarLookup_PreservesType()
    {
        context.Variables["a"] = 42;
        Run("b", "=", "$a");
        Assert.AreEqual(42, context.Variables["b"]);
    }

    [Test]
    public void Set_DictWrite_DollarLookup_Missing_WarnsNoWrite()
    {
        Run("b", "=", "$missing");
        Assert.IsFalse(context.Variables.ContainsKey("b"));
        StringAssert.Contains("not found", LastEntry().message);
    }

    [Test]
    public void Set_DictWrite_FindOneMatch_StoresGameObject()
    {
        var target = new GameObject("Target");
        created.Add(target);

        Run("x", "=", "find(name=\"Target\")");

        Assert.AreSame(target, context.Variables["x"]);
    }

    [Test]
    public void Set_DictWrite_FindZeroMatches_WarnsNoWrite()
    {
        Run("x", "=", "find(name=\"Nonexistent\")");
        Assert.IsFalse(context.Variables.ContainsKey("x"));
    }

    [Test]
    public void Set_DictWrite_FindMultiMatches_WarnsNoWrite()
    {
        var a = new GameObject("Dup")
        {
            tag = "Dup"
        };
        var b = new GameObject("Dup")
        {
            tag = "Dup"
        };
        created.Add(a);
        created.Add(b);

        Run("x", "=", "find(tag=\"Dup\")");

        Assert.IsFalse(context.Variables.ContainsKey("x"));
    }

    [Test]
    public void Set_UsageError_NoEquals()
    {
        Run("x");
        StringAssert.Contains("set", LastEntry().message);
    }

    [Test]
    public void Set_UsageError_EmptyRhs()
    {
        Run("x", "=");
        StringAssert.Contains("set", LastEntry().message);
    }

    [Test]
    public void Set_UsageError_TooManyLhsTokens()
    {
        Run("a", "b", "c", "=", "1");
        StringAssert.Contains("set", LastEntry().message);
    }

    [Test]
    public void Set_MemberWrite_MissingTarget_Warns()
    {
        Run("missing", "active", "=", "false");
        Assert.IsFalse(context.Variables.ContainsKey("active"));
        StringAssert.Contains("not a GameObject", LastEntry().message);
    }

    [Test]
    public void Set_MemberWrite_TargetNotGameObject_Warns()
    {
        context.Variables["x"] = 42;
        Run("x", "active", "=", "false");
        StringAssert.Contains("not a GameObject", LastEntry().message);
    }

    [Test]
    public void Set_MemberWrite_UnknownMember_Warns()
    {
        var target = new GameObject("Target");
        created.Add(target);
        context.Variables["t"] = target;

        Run("t", "nosuchmember", "=", "1");

        StringAssert.Contains("No member", LastEntry().message);
    }

    [Test]
    public void Set_MemberWrite_BuiltInActive()
    {
        var target = new GameObject("Target");
        created.Add(target);
        context.Variables["t"] = target;

        Run("t", "active", "=", "false");

        Assert.IsFalse(target.activeSelf);
    }

    [Test]
    public void Set_MemberWrite_BuiltInPosition()
    {
        var target = new GameObject("Target");
        created.Add(target);
        context.Variables["t"] = target;

        Run("t", "position", "=", "1", "2", "3");

        Assert.AreEqual(new Vector3(1, 2, 3), target.transform.position);
    }

    [Test]
    public void Set_MemberWrite_ConsoleMemberByAttributeName()
    {
        var target = new GameObject("Target");
        var component = target.AddComponent<TestComponent>();
        created.Add(target);
        context.Variables["t"] = target;

        Run("t", "spd", "=", "9");

        Assert.AreEqual(9f, component.speed);
    }

    [Test]
    public void Set_MemberWrite_ConsoleMemberDefaultName()
    {
        var target = new GameObject("Target");
        var component = target.AddComponent<TestComponent>();
        created.Add(target);
        context.Variables["t"] = target;

        Run("t", "health", "=", "7");

        Assert.AreEqual(7, component.health);
    }

    [Test]
    public void Set_MemberWrite_CoercionFailure_PrintsError()
    {
        var target = new GameObject("Target");
        target.AddComponent<TestComponent>();
        created.Add(target);
        context.Variables["t"] = target;

        Run("t", "health", "=", "notanint");

        StringAssert.Contains("Cannot set 'health'", LastEntry().message);
        StringAssert.Contains("expected Int32", LastEntry().message);
    }

    [Test]
    public void Set_MemberWrite_MultipleDeclarations_Warns()
    {
        var target = new GameObject("Target");
        target.AddComponent<TestComponent>();
        target.AddComponent<OtherComponent>();
        created.Add(target);
        context.Variables["t"] = target;

        Run("t", "health", "=", "7");

        StringAssert.Contains("multiple", LastEntry().message);
    }
}
