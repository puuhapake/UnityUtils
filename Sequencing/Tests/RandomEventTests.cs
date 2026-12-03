using System;
using System.Reflection;

using NUnit.Framework;

using UnityEngine;
using UnityEngine.Events;


public class RandomEventTests
{
    private GameObject gameObject;
    private RandomEvent target;

    [SetUp]
    public void SetUp()
    {
        gameObject = new GameObject("RandomEventTest");
        target = gameObject.AddComponent<RandomEvent>();
    }

    [TearDown]
    public void TearDown()
    {
        UnityEngine.Object.DestroyImmediate(gameObject);
    }

    private void SetEvents(UnityEvent[] events, float[] weights)
    {
        var type = typeof(RandomEvent).GetNestedType("WeightedEvent", BindingFlags.NonPublic);
        var weightField = type.GetField("weight");
        var invokeField = type.GetField("onInvoke");

        var array = Array.CreateInstance(type, events.Length);
        for (int i = 0; i < events.Length; i++)
        {
            var item = Activator.CreateInstance(type);
            weightField.SetValue(item, weights[i]);
            invokeField.SetValue(item, events[i]);
            array.SetValue(item, i);
        }

        Reflect.SetField(target, "events", array);
    }

    [Test]
    public void InvokeRandom_EmptyArray_DoesNotThrow()
    {
        SetEvents(new UnityEvent[0], new float[0]);

        Assert.DoesNotThrow(() => target.InvokeRandom());
    }

    [Test]
    public void InvokeRandom_AllWeightsZero_DoesNotFire()
    {
        var ev = new UnityEvent();
        bool fired = false;

        ev.AddListener(() => fired = true);
        SetEvents(new[] { ev }, new[] { 0f });
        target.InvokeRandom();

        Assert.IsFalse(fired);
    }

    [Test]
    public void InvokeRandom_SingleEvent_Fires()
    {
        var ev = new UnityEvent();
        bool fired = false;

        ev.AddListener(() => fired = true);
        SetEvents(new[] { ev }, new[] { 1f });
        target.InvokeRandom();

        Assert.IsTrue(fired);
    }

    [Test]
    public void InvokeRandom_TwoEvents_FiresExactlyOnePerCall()
    {
        int totalFired = 0;

        var a = new UnityEvent();
        var b = new UnityEvent();
        a.AddListener(() => totalFired++);
        b.AddListener(() => totalFired++);

        SetEvents(new[] { a, b }, new[] { 1f, 1f });

        for (int i = 0; i < 100; i++)
        {
            target.InvokeRandom();
        }

        Assert.AreEqual(100, totalFired);
    }
}
