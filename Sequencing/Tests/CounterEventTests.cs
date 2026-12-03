using NUnit.Framework;

using UnityEngine;
using UnityEngine.Events;


public class CounterEventTests
{
    private GameObject gameObject;
    private CounterEvent target;

    [SetUp]
    public void SetUp()
    {
        gameObject = new GameObject("CounterEventTest");
        target = gameObject.AddComponent<CounterEvent>();

        target.onCompleted = new UnityEvent();
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(gameObject);
    }

    [Test]
    public void Increment_ToTarget_Fires()
    {
        target.TargetValue(1);

        int count = 0;
        target.onCompleted.AddListener(() => count++);
        target.Increment();

        Assert.AreEqual(1, count);
    }

    [Test]
    public void Increment_Overshoot_DoesNotFire_CurrentBehavior()
    {
        // Documents gap: target 2, Add(3) skips the equality check.
        target.TargetValue(2);

        int count = 0;
        target.onCompleted.AddListener(() => count++);
        target.Add(3);

        Assert.AreEqual(0, count);
    }

    [Test]
    public void Decrement_ThroughTarget_Fires()
    {
        target.TargetValue(2);
        target.Add(3);

        int count = 0;
        target.onCompleted.AddListener(() => count++);
        target.Decrement();

        Assert.AreEqual(1, count);
    }

    [Test]
    public void ResetValue_SetsToZero()
    {
        target.Add(5);
        target.ResetValue();

        Assert.AreEqual(0, Reflect.GetField<int>(target, "value"));
    }

    [Test]
    public void ResetValue_WhenTargetIsZero_Fires()
    {
        target.TargetValue(0);
        target.Add(5);

        int count = 0;
        target.onCompleted.AddListener(() => count++);
        target.ResetValue();

        Assert.AreEqual(1, count);
    }

    [Test]
    public void TargetValue_ChangedAfterValueExists_DoesNotFireImmediately()
    {
        target.Add(2);

        int count = 0;
        target.onCompleted.AddListener(() => count++);
        target.TargetValue(2);

        Assert.AreEqual(0, count);
    }
}
