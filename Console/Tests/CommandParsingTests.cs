using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;


public class CommandParsingTests
{
    private GameObject go;
    private Console console;

    private class EchoCommand : IConsoleCommand
    {
        public string Name => "echo";
        public string Usage => "echo <args>";
        public string Description => "";
        public string Execute(string[] args, ConsoleContext context) => string.Join("|", args);
    }

    private class FakeValueCommand : IConsoleValueCommand
    {
        public string Name => "v";
        public string Usage => "";
        public string Description => "";
        public bool TryEvaluate(string[] args, ConsoleContext context, out object value, out string output)
        {
            value = string.Join("|", args);
            output = "v:" + value;
            return true;
        }
    }

    [SetUp]
    public void SetUp()
    {
        go = new GameObject("ConsoleTest");
        console = go.AddComponent<Console>();
        
        console.Register(new EchoCommand());
        console.RegisterValue(new FakeValueCommand());
        
        console.Open();
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(go);
    }

    private string LastOutput()
    {
        var entries = console.Buffer.Entries;
        return entries.Count > 0 ? entries[entries.Count - 1].message : null;
    }

    [Test]
    public void Execute_EmptyOrWhitespace_NoOp()
    {
        console.Execute("");
        console.Execute("   ");

        Assert.AreEqual(0, console.Buffer.Entries.Count);
    }

    [Test]
    public void Execute_WhileClosed_NoOp()
    {
        console.Close();
        console.Execute("echo hi");

        Assert.AreEqual(0, console.Buffer.Entries.Count);
    }

    [Test]
    public void Execute_TrimsAndSplitsOnWhitespace()
    {
        console.Execute("  echo   hello   world  ");

        Assert.AreEqual("hello|world", LastOutput());
    }

    [Test]
    public void Execute_PreservesTokensInsideParens()
    {
        console.Execute("echo find(tag=\"Player\", name=\"Boss\")");

        Assert.AreEqual("find(tag=\"Player\", name=\"Boss\")", LastOutput());
    }

    [Test]
    public void Execute_RemovesRichTextTags()
    {
        console.Execute("echo <color=red>hello</color>");

        Assert.AreEqual("hello", LastOutput());
    }

    [Test]
    public void Execute_CommandNameCaseInsensitive()
    {
        console.Execute("ECHO hi");

        Assert.AreEqual("hi", LastOutput());
    }

    [Test]
    public void Execute_UnknownCommand_Warns()
    {
        console.Execute("nosuchcmd");
        var entry = console.Buffer.Entries[console.Buffer.Entries.Count - 1];

        Assert.AreEqual(LogType.Warning, entry.type);
        StringAssert.Contains("nosuchcmd", entry.message);
    }

    [Test]
    public void Execute_ValueCommand_DispatchedByName_PrintsOutput()
    {
        console.Execute("v(a,b)");
        Assert.AreEqual("v:a,b", LastOutput());
    }

    [Test]
    public void Execute_ValueCommand_Unknown_Warns()
    {
        console.Execute("nosuchvalue(a)");
        var entry = console.Buffer.Entries[console.Buffer.Entries.Count - 1];

        Assert.AreEqual(LogType.Warning, entry.type);
    }
}
