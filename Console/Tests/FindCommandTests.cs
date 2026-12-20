using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;


public class FindCommandTests
{
    private LogBuffer buffer;
    private ConsoleContext context;
    private FindCommand find;
    private readonly List<GameObject> created = new();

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
        find = new FindCommand();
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

    private GameObject Make(string name, string tag = "Untagged")
    {
        var go = new GameObject(name)
        {
            tag = tag
        };
        created.Add(go);
        return go;
    }

    private LogEntry LastEntry()
    {
        var e = buffer.Entries;
        return e.Count > 0 ? e[e.Count - 1] : null;
    }

    private bool Eval(string paramsString, out object value, out string output)
    {
        return FindCommand.TryEvaluateParams(paramsString, context, out value, out output);
    }

    [Test]
    public void Find_EmptyParams_RequiresParameter()
    {
        Assert.IsFalse(Eval("", out _, out _));
        Assert.AreEqual(LogType.Error, LastEntry().type);
        StringAssert.Contains("at least one parameter", LastEntry().message);
    }

    [Test]
    public void Find_UnknownKey_Errors()
    {
        Assert.IsFalse(Eval("color=\"red\"", out _, out _));
        StringAssert.Contains("unknown parameter", LastEntry().message);
    }

    [Test]
    public void Find_MalformedParam_Errors()
    {
        Assert.IsFalse(Eval("tag", out _, out _));
        StringAssert.Contains("malformed", LastEntry().message);
    }

    [Test]
    public void Find_ByTag_OneMatch_ReturnsGameObject()
    {
        var go = Make("Player", "Player");
        Assert.IsTrue(Eval("tag=\"Player\"", out object value, out _));
        Assert.AreSame(go, value);
    }

    [Test]
    public void Find_ByName_OneMatch_ReturnsGameObject()
    {
        var go = Make("Boss");
        Assert.IsTrue(Eval("name=\"Boss\"", out object value, out _));
        Assert.AreSame(go, value);
    }

    [Test]
    public void Find_TagAndName_AllMustMatch()
    {
        Make("Boss", "Enemy");
        var boss = Make("Boss", "Boss");
        Assert.IsTrue(Eval("tag=\"Boss\",name=\"Boss\"", out object value, out _));
        Assert.AreSame(boss, value);
    }

    [Test]
    public void Find_TrimsWhitespaceAroundEquals()
    {
        var go = Make("Player", "Player");
        Assert.IsTrue(Eval("tag = \"Player\"", out object value, out _));
        Assert.AreSame(go, value);
    }

    [Test]
    public void Find_ZeroMatches_ReturnsFalse()
    {
        Assert.IsFalse(Eval("name=\"Nonexistent\"", out object value, out _));
        Assert.IsNull(value);
        StringAssert.Contains("0 matches", LastEntry().message);
    }

    [Test]
    public void Find_MultipleMatches_ReturnsFalse_WithAlternatives()
    {
        var a = Make("Dup", "Dup");
        var b = Make("Dup", "Dup");

        Assert.IsFalse(Eval("tag=\"Dup\"", out object value, out string output));
        Assert.IsNull(value);
        StringAssert.Contains(a.name, output);
        StringAssert.Contains(b.name, output);
    }
}
