using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;


public class GetCommandTests
{
    private LogBuffer buffer;
    private ConsoleContext context;
    private GetCommand get;
    private readonly List<GameObject> created = new();

    public class TestComponent : MonoBehaviour, ConsoleAccessible
    {
        [ConsoleMember] public int health = 100;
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
        get = new GetCommand();
    }

    [TearDown]
    public void TearDown()
    {
        foreach (var go in created)
        {
            Object.DestroyImmediate(go);
        }

        created.Clear();
    }

    private string LastOutput()
    {
        var e = buffer.Entries;
        return e.Count > 0 ? e[e.Count - 1].message : null;
    }

    [Test]
    public void Get_Variable_PrintsNameValueType()
    {
        context.Variables["x"] = 42;
        get.Execute(new[] { "x" }, context);
        StringAssert.Contains("x", LastOutput());
        StringAssert.Contains("42", LastOutput());
        StringAssert.Contains("Int32", LastOutput());
    }

    [Test]
    public void Get_MissingVariable_Warns()
    {
        get.Execute(new[] { "missing" }, context);
        StringAssert.Contains("not found", LastOutput());
    }

    [Test]
    public void Get_NoArgs_UsageError()
    {
        get.Execute(new string[0], context);
        StringAssert.Contains("get", LastOutput());
    }

    [Test]
    public void Get_TooManyArgs_UsageError()
    {
        get.Execute(new[] { "a", "b", "c" }, context);
        StringAssert.Contains("get", LastOutput());
    }

    [Test]
    public void Get_TwoArgs_MissingTarget_Warns()
    {
        get.Execute(new[] { "missing", "health" }, context);
        StringAssert.Contains("not a GameObject", LastOutput());
    }

    [Test]
    public void Get_TwoArgs_NotGameObject_Warns()
    {
        context.Variables["x"] = 42;
        get.Execute(new[] { "x", "health" }, context);
        StringAssert.Contains("not a GameObject", LastOutput());
    }

    [Test]
    public void Get_TwoArgs_Member_PrintsValue()
    {
        var target = new GameObject("Target");
        var component = target.AddComponent<TestComponent>();
        component.health = 42;
        created.Add(target);
        context.Variables["t"] = target;

        get.Execute(new[] { "t", "health" }, context);

        StringAssert.Contains("42", LastOutput());
        StringAssert.Contains("Int32", LastOutput());
    }

    [Test]
    public void Get_TwoArgs_UnknownMember_Warns()
    {
        var target = new GameObject("Target");
        target.AddComponent<TestComponent>();
        created.Add(target);
        context.Variables["t"] = target;

        get.Execute(new[] { "t", "nosuchmember" }, context);

        StringAssert.Contains("No member", LastOutput());
    }

    [Test]
    public void Get_TwoArgs_BuiltInActive_Prints()
    {
        var target = new GameObject("Target");
        created.Add(target);
        context.Variables["t"] = target;

        get.Execute(new[] { "t", "active" }, context);

        StringAssert.Contains("true", LastOutput());
    }
}
