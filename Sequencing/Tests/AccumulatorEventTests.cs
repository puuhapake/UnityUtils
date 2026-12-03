using NUnit.Framework;

using UnityEngine;
using UnityEngine.Events;


public class AccumulatorEventTests
{
    private GameObject gameObject;
    private AccumulatorEvent target;

    [SetUp]
    public void SetUp()
    {
        gameObject = new GameObject("AccumulatorEventTest");
        target = gameObject.AddComponent<AccumulatorEvent>();
        
        target.onCompleted = new UnityEvent();
        target.onProgressChanged = new UnityEvent<float>();
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(gameObject);
    }

    [Test]
    public void Progress_TargetZero_ReturnsZero()
    {
        Reflect.SetField(target, "targetValue", 0f);
        Reflect.SetField(target, "value", 5f);

        Assert.AreEqual(0f, target.Progress);
    }

    [Test]
    public void Progress_Halfway_ReturnsHalf()
    {
        Reflect.SetField(target, "targetValue", 1f);
        Reflect.SetField(target, "value", 0.5f);

        Assert.AreEqual(0.5f, target.Progress, 1e-5f);
    }

    [Test]
    public void TargetValue_Negative_ClampsToZero()
    {
        target.TargetValue(-1f);

        Assert.AreEqual(0f, Reflect.GetField<float>(target, "targetValue"));
    }

    [Test]
    public void Accumulate_BelowTarget_DoesNotFireOnCompleted()
    {
        Reflect.SetField(target, "targetValue", 1f);
        Reflect.SetField(target, "value", 0.5f);

        bool fired = false;
        target.onCompleted.AddListener(() => fired = true);
        target.Accumulate();

        Assert.IsFalse(fired);
    }

    [Test]
    public void Accumulate_AtTarget_FiresOnCompleted()
    {
        Reflect.SetField(target, "targetValue", 1f);
        Reflect.SetField(target, "value", 1f);

        bool fired = false;
        target.onCompleted.AddListener(() => fired = true);
        target.Accumulate();

        Assert.IsTrue(fired);
    }

    [Test]
    public void Accumulate_BelowTarget_FiresOnValueChangedWithProgress()
    {
        Reflect.SetField(target, "targetValue", 2f);
        Reflect.SetField(target, "value", 0.5f);

        float captured = -1f;
        target.onProgressChanged.AddListener(p => captured = p);

        target.Accumulate();

        float actualValue = Reflect.GetField<float>(target, "value");
        Assert.AreEqual(actualValue / 2f, captured, 1e-5f);
    }

    [Test]
    public void Accumulate_SetsActiveFlag()
    {
        Reflect.SetField(target, "targetValue", 1f);
        Reflect.SetField(target, "value", 0f);

        target.Accumulate();

        Assert.IsTrue(Reflect.GetField<bool>(target, "active"));
    }

    [Test]
    public void Update_AfterAccumulate_SkipsDecayEvenAtHighRate()
    {
        Reflect.SetField(target, "targetValue", 1f);
        Reflect.SetField(target, "value", 0.5f);
        Reflect.SetField(target, "decayRate", 100f);

        target.Accumulate();
        float afterAccumulate = Reflect.GetField<float>(target, "value");

        Reflect.InvokePrivate(target, "Update");

        Assert.IsFalse(Reflect.GetField<bool>(target, "active"));
        Assert.AreEqual(afterAccumulate, Reflect.GetField<float>(target, "value"), 1e-5f);
    }

    [Test]
    public void Accumulate_RepeatedAfterCompletion_FiresOnCompletedEachTime()
    {
        // Regression note: current behavior fires every Accumulate after completion.
        // Update this test if a latch is added.
        Reflect.SetField(target, "targetValue", 1f);
        Reflect.SetField(target, "value", 1f);
        int count = 0;
        target.onCompleted.AddListener(() => count++);

        target.Accumulate();
        target.Accumulate();
        target.Accumulate();

        Assert.AreEqual(3, count);
    }
}
