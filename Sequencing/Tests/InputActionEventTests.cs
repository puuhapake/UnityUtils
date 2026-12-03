using System.Reflection;

using NUnit.Framework;

using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Events;


public class InputActionEventTests
{
    private GameObject gameObject;
    private InputActionEvent target;
    private InputAction action;
    private InputActionReference reference;
    private InputActionAsset asset;

    [SetUp]
    public void SetUp()
    {
        asset = ScriptableObject.CreateInstance<InputActionAsset>();
        action = asset.AddActionMap("TestMap").AddAction("test", InputActionType.Button);
        reference = InputActionReference.Create(action);

        gameObject = new GameObject("InputActionEventTest");

        gameObject.SetActive(false);
        target = gameObject.AddComponent<InputActionEvent>();
        Reflect.SetField(target, "inputAction", reference);

        target.OnKeyDown = new UnityEvent();
        target.OnKeyUp = new UnityEvent();
        target.OnKey = new UnityEvent();

        gameObject.SetActive(true);
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(gameObject);
        Object.DestroyImmediate(reference);
        Object.DestroyImmediate(asset);
    }

    private void InvokeCallback(string name)
    {
        var flags = BindingFlags.NonPublic | BindingFlags.Instance;
        var method = typeof(InputActionEvent).GetMethod(name, flags);

        method.Invoke(target, new object[] { default(InputAction.CallbackContext) });
    }

    [Test]
    public void Action_started_CanInvokeTrue_FiresOnKeyDown()
    {
        target.CanInvoke(true);
        int count = 0;

        target.OnKeyDown.AddListener(() => count++);
        InvokeCallback("Action_started");

        Assert.AreEqual(1, count);
    }

    [Test]
    public void Action_started_CanInvokeFalse_DoesNotFire()
    {
        target.CanInvoke(false);
        int count = 0;

        target.OnKeyDown.AddListener(() => count++);
        InvokeCallback("Action_started");

        Assert.AreEqual(0, count);
    }

    [Test]
    public void Action_performed_CanInvokeTrue_FiresOnKey()
    {
        target.CanInvoke(true);
        int count = 0;

        target.OnKey.AddListener(() => count++);
        InvokeCallback("Action_performed");

        Assert.AreEqual(1, count);
    }

    [Test]
    public void Action_canceled_CanInvokeTrue_FiresOnKeyUp()
    {
        target.CanInvoke(true);
        int count = 0;

        target.OnKeyUp.AddListener(() => count++);
        InvokeCallback("Action_canceled");

        Assert.AreEqual(1, count);
    }
}
