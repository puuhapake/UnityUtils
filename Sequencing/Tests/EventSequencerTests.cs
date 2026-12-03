using System.Collections;
using System.Collections.Generic;
using System.Reflection;

using NUnit.Framework;

using UnityEngine;
using UnityEngine.Events;


public class EventSequencerTests
{
    private GameObject gameObject;
    private EventSequencer target;

    [SetUp]
    public void SetUp()
    {
        gameObject = new GameObject("EventSequencerTest");
        target = gameObject.AddComponent<EventSequencer>();
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(gameObject);
    }

    private static EventSequencer.DelayedEvent MakeEvent(float delay, bool realTime, UnityAction cb)
    {
        var ev = new EventSequencer.DelayedEvent
        {
            delay = delay,
            realTime = realTime,
            onInvoke = new UnityEvent()
        };
        ev.onInvoke.AddListener(cb);
        
        return ev;
    }

    private IEnumerator GetInvokeEvents()
    {
        var flags = BindingFlags.NonPublic | BindingFlags.Instance;
        var method = typeof(EventSequencer).GetMethod("InvokeEvents", flags);

        return (IEnumerator)method.Invoke(target, null);
    }

    [Test]
    public void InvokeEvents_EmptyArray_ExitsImmediately()
    {
        Reflect.SetField(target, "events", new EventSequencer.DelayedEvent[0]);
        Assert.IsFalse(GetInvokeEvents().MoveNext());
    }

    [Test]
    public void InvokeEvents_MultipleEvents_InvokeInOrder()
    {
        var order = new List<int>();
        Reflect.SetField(target, "events", new[]
        {
            MakeEvent(0f, false, () => order.Add(0)),
            MakeEvent(0f, false, () => order.Add(1)),
            MakeEvent(0f, false, () => order.Add(2))
        });

        var enumerator = GetInvokeEvents();
        while (enumerator.MoveNext()) { }

        CollectionAssert.AreEqual(new[] { 0, 1, 2 }, order);
    }

    [Test]
    public void InvokeEvents_ScaledDelay_YieldsWaitForSeconds()
    {
        Reflect.SetField(target, "events", new[] { MakeEvent(0.5f, false, () => { }) });

        var enumerator = GetInvokeEvents();
        enumerator.MoveNext();

        Assert.IsInstanceOf<WaitForSeconds>(enumerator.Current);
    }

    [Test]
    public void InvokeEvents_RealTimeDelay_YieldsWaitForSecondsRealtime()
    {
        Reflect.SetField(target, "events", new[] { MakeEvent(0.5f, true, () => { }) });

        var enumerator = GetInvokeEvents();
        enumerator.MoveNext();

        Assert.IsInstanceOf<WaitForSecondsRealtime>(enumerator.Current);
    }

    [Test]
    public void InvokeEvents_NullEventsArray_Throws_CurrentBehavior()
    {
        Reflect.SetField(target, "events", null);
        var enumerator = GetInvokeEvents();

        Assert.Throws<System.NullReferenceException>(() => enumerator.MoveNext());
    }
}
