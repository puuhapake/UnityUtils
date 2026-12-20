using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;


public class MemberReflectionTests
{
    private readonly List<GameObject> created = new();

    public class TestComponent : MonoBehaviour, ConsoleAccessible
    {
        [ConsoleMember] public int health = 1;
        [ConsoleMember("spd")] public float speed = 2f;

        [ConsoleCommand("greet", description: "Greets", usage: "greet", "hi", "hey")]
        public string Greet() => "hello";

        [ConsoleCommand("echo", description: "Echo")]
        public string Echo(string s) => s;

        public int untagged = 0;
    }

    public class OtherComponent : MonoBehaviour, ConsoleAccessible
    {
        [ConsoleMember] public int health = 3;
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

    private GameObject MakeWith<T>() where T : MonoBehaviour
    {
        var go = new GameObject(typeof(T).Name);
        go.AddComponent<T>();
        created.Add(go);
        return go;
    }

    [Test]
    public void TryResolveMember_BuiltInActive()
    {
        var go = MakeWith<TestComponent>();
        Assert.IsTrue(MemberReflection.TryResolveMember(go, "active", out var acc, out _));
        Assert.AreEqual(typeof(bool), acc.Type);
        acc.Set(true);
        Assert.IsTrue(go.activeSelf);
        acc.Set(false);
        Assert.IsFalse(go.activeSelf);
    }

    [Test]
    public void TryResolveMember_BuiltInPosition()
    {
        var go = MakeWith<TestComponent>();
        Assert.IsTrue(MemberReflection.TryResolveMember(go, "position", out var acc, out _));
        Assert.AreEqual(typeof(Vector3), acc.Type);
        acc.Set(new Vector3(1, 2, 3));
        Assert.AreEqual(new Vector3(1, 2, 3), go.transform.position);
    }

    [Test]
    public void TryResolveMember_Field_DefaultName()
    {
        var go = MakeWith<TestComponent>();
        Assert.IsTrue(MemberReflection.TryResolveMember(go, "health", out var acc, out _));
        Assert.AreEqual(typeof(int), acc.Type);
        acc.Set(9);
        Assert.AreEqual(9, go.GetComponent<TestComponent>().health);
    }

    [Test]
    public void TryResolveMember_Field_AttributeName()
    {
        var go = MakeWith<TestComponent>();
        Assert.IsTrue(MemberReflection.TryResolveMember(go, "spd", out var acc, out _));
        Assert.AreEqual(typeof(float), acc.Type);
    }

    [Test]
    public void TryResolveMember_UntaggedField_NotResolved()
    {
        var go = MakeWith<TestComponent>();
        Assert.IsFalse(MemberReflection.TryResolveMember(go, "untagged", out _, out _));
    }

    [Test]
    public void TryResolveMember_UnknownMember_Fails()
    {
        var go = MakeWith<TestComponent>();
        Assert.IsFalse(MemberReflection.TryResolveMember(go, "nosuchmember", out _, out string error));
        StringAssert.Contains("No member", error);
    }

    [Test]
    public void TryResolveMember_MultipleOwners_Fails()
    {
        var go = new GameObject("Multi");
        go.AddComponent<TestComponent>();
        go.AddComponent<OtherComponent>();
        created.Add(go);

        Assert.IsFalse(MemberReflection.TryResolveMember(go, "health", out _, out string error));
        StringAssert.Contains("multiple", error);
    }

    [Test]
    public void GetCommandMap_ResolvesPrimaryAndAliases()
    {
        var map = MemberReflection.GetCommandMap(typeof(TestComponent));
        Assert.IsTrue(map.ContainsKey("greet"));
        Assert.IsTrue(map.ContainsKey("hi"));
        Assert.IsTrue(map.ContainsKey("hey"));
        Assert.IsTrue(map.ContainsKey("echo"));
    }

    [Test]
    public void GetCommandMap_FiltersUntaggedMethods()
    {
        var map = MemberReflection.GetCommandMap(typeof(TestComponent));
        Assert.IsFalse(map.ContainsKey("Equals"));
        Assert.IsFalse(map.ContainsKey("ToString"));
    }

    [Test]
    public void GetCommandMap_CachesPerType()
    {
        var a = MemberReflection.GetCommandMap(typeof(TestComponent));
        var b = MemberReflection.GetCommandMap(typeof(TestComponent));
        Assert.AreSame(a, b);
    }
}
