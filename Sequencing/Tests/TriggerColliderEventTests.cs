using System.Reflection;

using NUnit.Framework;

using UnityEngine;
using UnityEngine.Events;


public class TriggerColliderEventTests
{
    private GameObject gameObject;
    private TriggerColliderEvent target;
    private GameObject other;

    [SetUp]
    public void SetUp()
    {
        gameObject = new GameObject("TriggerTest");
        gameObject.AddComponent<BoxCollider>();
        target = gameObject.AddComponent<TriggerColliderEvent>();

        target.onTriggerEnter = new UnityEvent();
        target.onTriggerExit = new UnityEvent();
        target.onTriggerStay = new UnityEvent();

        other = new GameObject("Other");
        other.AddComponent<BoxCollider>();

        Reflect.SetField(target, "target", other);
        Reflect.SetField(target, "canInvoke", true);
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(gameObject);
        Object.DestroyImmediate(other);
    }

    private void InvokeTrigger(string methodName, Collider collider)
    {
        var flags = BindingFlags.NonPublic | BindingFlags.Instance;
        var method = typeof(TriggerColliderEvent).GetMethod(methodName, flags);

        method.Invoke(target, new object[] { collider });
    }

    [Test]
    public void OnTriggerEnter_MatchingTarget_Fires()
    {
        bool fired = false;

        target.onTriggerEnter.AddListener(() => fired = true);
        InvokeTrigger("OnTriggerEnter", other.GetComponent<Collider>());
        
        Assert.IsTrue(fired);
    }

    [Test]
    public void OnTriggerEnter_WrongTarget_DoesNotFire()
    {
        var different = new GameObject("Different");
        different.AddComponent<BoxCollider>();
        bool fired = false;
        
        target.onTriggerEnter.AddListener(() => fired = true);
        InvokeTrigger("OnTriggerEnter", different.GetComponent<Collider>());
        
        Assert.IsFalse(fired);
        Object.DestroyImmediate(different);
    }

    [Test]
    public void OnTriggerEnter_CanInvokeFalse_DoesNotFire()
    {
        target.CanInvoke(false);
        bool fired = false;

        target.onTriggerEnter.AddListener(() => fired = true);
        InvokeTrigger("OnTriggerEnter", other.GetComponent<Collider>());
        
        Assert.IsFalse(fired);
    }

    [Test]
    public void OnTriggerStay_MatchingTarget_Fires()
    {
        bool fired = false;
        
        target.onTriggerStay.AddListener(() => fired = true);
        InvokeTrigger("OnTriggerStay", other.GetComponent<Collider>());
        
        Assert.IsTrue(fired);
    }

    [Test]
    public void OnTriggerExit_MatchingTarget_Fires()
    {
        bool fired = false;
        
        target.onTriggerExit.AddListener(() => fired = true);
        InvokeTrigger("OnTriggerExit", other.GetComponent<Collider>());
        
        Assert.IsTrue(fired);
    }
}
