using System;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;


public class ConsoleCommandTests
{
    private GameObject consoleGo;
    private GameObject componentGo;
    private Console console;

    public class TestCommandComponent : MonoBehaviour, ConsoleAccessible
    {
        [ConsoleCommand("answer", description: "Returns 42", usage: "answer")]
        public string Answer() => "42";

        [ConsoleCommand("echo", description: "Echo", usage: "echo <text>", "ec")]
        public string Echo(string text) => text;

        [ConsoleCommand("add", description: "Add", usage: "add <a> <b>")]
        public string Add(int a, int b) => (a + b).ToString();

        [ConsoleCommand("fail", description: "Fail", usage: "fail")]
        public string Fail() => throw new Exception("boom");
    }

    public class DuplicateComponent : MonoBehaviour, ConsoleAccessible
    {
        [ConsoleCommand("echo", description: "Dup", usage: "echo <text>")]
        public string Echo(string text) => "from-duplicate";
    }

    private class ManualEcho : IConsoleCommand
    {
        public string Name => "echo";
        public string Usage => "";
        public string Description => "";
        public string Execute(string[] args, ConsoleContext context) => "manual";
    }

    [SetUp]
    public void SetUp()
    {
        LogAssert.ignoreFailingMessages = true;
        consoleGo = new GameObject("Console");
        console = consoleGo.AddComponent<Console>();
    }

    [TearDown]
    public void TearDown()
    {
        LogAssert.ignoreFailingMessages = false;

        if (componentGo != null)
        {
            UnityEngine.Object.DestroyImmediate(componentGo);
        }

        if (consoleGo != null)
        {
            UnityEngine.Object.DestroyImmediate(consoleGo);
        }
    }

    private void CreateComponent<T>() where T : MonoBehaviour
    {
        componentGo = new GameObject("Component");
        componentGo.AddComponent<T>();
    }

    private string LastOutput()
    {
        var entries = console.Buffer.Entries;
        return entries.Count > 0 ? entries[entries.Count - 1].message : null;
    }

    [Test]
    public void Open_RegistersConsoleCommandMethods()
    {
        CreateComponent<TestCommandComponent>();
        console.Open();
        console.Execute("answer");

        Assert.AreEqual("42", LastOutput());
    }

    [Test]
    public void Open_RegistersAliases()
    {
        CreateComponent<TestCommandComponent>();
        console.Open();
        console.Execute("ec hello");

        Assert.AreEqual("hello", LastOutput());
    }

    [Test]
    public void Execute_ValidatesArgCount_Warns()
    {
        CreateComponent<TestCommandComponent>();
        console.Open();
        console.Execute("add 1");
        var entry = console.Buffer.Entries[console.Buffer.Entries.Count - 1];

        Assert.AreEqual(LogType.Warning, entry.type);
    }

    [Test]
    public void Execute_CoercesArgs_Int()
    {
        CreateComponent<TestCommandComponent>();
        console.Open();
        console.Execute("add 2 3");

        Assert.AreEqual("5", LastOutput());
    }

    [Test]
    public void Execute_CoercionFailure_Warns()
    {
        CreateComponent<TestCommandComponent>();
        console.Open();
        console.Execute("add 2 notanint");
        var entry = console.Buffer.Entries[console.Buffer.Entries.Count - 1];

        Assert.AreEqual(LogType.Warning, entry.type);
    }

    [Test]
    public void Execute_ExceptionCaught_Printed()
    {
        CreateComponent<TestCommandComponent>();
        console.Open();
        console.Execute("fail");
        var entry = console.Buffer.Entries[console.Buffer.Entries.Count - 1];

        StringAssert.Contains("boom", entry.message);
    }

    [Test]
    public void Open_DuplicateName_FirstWins()
    {
        console.Register(new ManualEcho());
        CreateComponent<DuplicateComponent>();
        console.Open();
        console.Execute("echo hi");

        Assert.AreEqual("manual", LastOutput());
    }

    [Test]
    public void Open_IsIdempotent()
    {
        CreateComponent<TestCommandComponent>();
        console.Open();
        console.Open();
        console.Execute("answer");

        Assert.AreEqual("42", LastOutput());
    }
}
