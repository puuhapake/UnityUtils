using NUnit.Framework;

using UnityEngine;
using UnityEngine.Events;


public class AlwaysLookAtTests
{
    private GameObject gameObject;
    private AlwaysLookAt target;
    private GameObject targetObject;

    [SetUp]
    public void SetUp()
    {
        gameObject = new GameObject("AlwaysLookAtTest");
        target = gameObject.AddComponent<AlwaysLookAt>();

        targetObject = new GameObject("Target");
        targetObject.transform.position = new Vector3(10f, 0f, 0f);

        Reflect.SetField(target, "target", targetObject.transform);
        Reflect.SetField(target, "speed", 1f);
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(gameObject);
        Object.DestroyImmediate(targetObject);
    }

    [Test]
    public void Update_RotateDisabled_DoesNotRotate()
    {
        target.Rotate(false);
        var original = gameObject.transform.rotation;
        Reflect.InvokePrivate(target, "Update");

        Assert.AreEqual(original, gameObject.transform.rotation);
    }

    [Test]
    public void Update_TargetAtSamePosition_DoesNotRotate()
    {
        targetObject.transform.position = gameObject.transform.position;
        var original = gameObject.transform.rotation;
        Reflect.InvokePrivate(target, "Update");

        Assert.AreEqual(original, gameObject.transform.rotation);
    }
}

public class LookingAtEventTests
{
    private GameObject gameObject;
    private LookingAtEvent target;
    private GameObject cameraObject;

    [SetUp]
    public void SetUp()
    {
        gameObject = new GameObject("LookingAtTest");
        gameObject.transform.position = Vector3.zero;
        
        target = gameObject.AddComponent<LookingAtEvent>();
        target.onPlayerLook = new UnityEvent();

        cameraObject = new GameObject("Camera");
        cameraObject.AddComponent<Camera>();
        cameraObject.transform.SetPositionAndRotation(
            new Vector3(0f, 0f, -5f), 
            Quaternion.identity
        );
        
        Reflect.SetField(target, "playerCamera", cameraObject.transform);
        Reflect.SetField(target, "lookThreshold", 0.9f);
        Reflect.SetField(target, "distanceLimit", 10f);
        Reflect.SetField(target, "canInvoke", true);
        Reflect.SetField(target, "continuous", false);
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(gameObject);
        Object.DestroyImmediate(cameraObject);
    }

    [Test]
    public void Update_CanInvokeFalse_DoesNotFire()
    {
        target.CanInvoke(false);
        bool fired = false;

        target.onPlayerLook.AddListener(() => fired = true);
        Reflect.InvokePrivate(target, "Update");

        Assert.IsFalse(fired);
    }

    [Test]
    public void Update_LookingAtTarget_Fires()
    {
        bool fired = false;

        target.onPlayerLook.AddListener(() => fired = true);
        Reflect.InvokePrivate(target, "Update");

        Assert.IsTrue(fired);
    }

    [Test]
    public void Update_TargetBehindCamera_DoesNotFire()
    {
        cameraObject.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
        bool fired = false;

        target.onPlayerLook.AddListener(() => fired = true);
        Reflect.InvokePrivate(target, "Update");

        Assert.IsFalse(fired);
    }

    [Test]
    public void Update_BeyondDistanceLimit_DoesNotFire()
    {
        cameraObject.transform.position = new Vector3(0f, 0f, -20f);
        bool fired = false;

        target.onPlayerLook.AddListener(() => fired = true);
        Reflect.InvokePrivate(target, "Update");

        Assert.IsFalse(fired);
    }

    [Test]
    public void Update_AngleBelowThreshold_DoesNotFire()
    {
        cameraObject.transform.position = new Vector3(5f, 0f, -5f);
        bool fired = false;

        target.onPlayerLook.AddListener(() => fired = true);
        Reflect.InvokePrivate(target, "Update");

        Assert.IsFalse(fired);
    }

    [Test]
    public void Update_NonContinuous_FiresOnceThenDisables()
    {
        int count = 0;

        target.onPlayerLook.AddListener(() => count++);
        Reflect.InvokePrivate(target, "Update");
        Reflect.InvokePrivate(target, "Update");

        Assert.AreEqual(1, count);
        Assert.IsFalse(Reflect.GetField<bool>(target, "canInvoke"));
    }

    [Test]
    public void Update_Continuous_FiresEveryFrame()
    {
        Reflect.SetField(target, "continuous", true);
        int count = 0;

        target.onPlayerLook.AddListener(() => count++);
        Reflect.InvokePrivate(target, "Update");
        Reflect.InvokePrivate(target, "Update");

        Assert.AreEqual(2, count);
    }
}

public class LookAwayEventTests
{
    private GameObject gameObject;
    private LookAwayEvent target;
    private GameObject cameraObject;
    private Camera cameraComponent;

    [SetUp]
    public void SetUp()
    {
        gameObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
        gameObject.name = "LookAwayTest";
        gameObject.transform.position = Vector3.zero;
        target = gameObject.AddComponent<LookAwayEvent>();
        target.onLookAway = new UnityEvent();

        cameraObject = new GameObject("Camera");
        cameraComponent = cameraObject.AddComponent<Camera>();
        cameraObject.transform.SetPositionAndRotation(
            new Vector3(0f, 0f, -5f),
            Quaternion.identity
            );

        Reflect.InvokePrivate(target, "Awake");
        Reflect.SetField(target, "playerCamera", cameraComponent);
        Reflect.SetField(target, "canInvoke", true);
        Reflect.SetField(target, "continuous", false);
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(gameObject);
        Object.DestroyImmediate(cameraObject);
    }

    [Test]
    public void Update_Visible_DoesNotFire()
    {
        bool fired = false;

        target.onLookAway.AddListener(() => fired = true);
        Reflect.InvokePrivate(target, "Update");

        Assert.IsFalse(fired);
    }

    [Test]
    public void Update_NotVisible_Fires()
    {
        cameraObject.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
        bool fired = false;

        target.onLookAway.AddListener(() => fired = true);
        Reflect.InvokePrivate(target, "Update");

        Assert.IsTrue(fired);
    }

    [Test]
    public void Update_CanInvokeFalse_DoesNotFire()
    {
        cameraObject.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
        target.CanInvoke(false);
        bool fired = false;

        target.onLookAway.AddListener(() => fired = true);
        Reflect.InvokePrivate(target, "Update");

        Assert.IsFalse(fired);
    }

    [Test]
    public void Update_NonContinuous_FiresOnceThenDisables()
    {
        cameraObject.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
        int count = 0;

        target.onLookAway.AddListener(() => count++);
        Reflect.InvokePrivate(target, "Update");
        Reflect.InvokePrivate(target, "Update");

        Assert.AreEqual(1, count);
        Assert.IsFalse(Reflect.GetField<bool>(target, "canInvoke"));
    }

    [Test]
    public void Update_Continuous_FiresEveryFrameWhileAway()
    {
        cameraObject.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
        Reflect.SetField(target, "continuous", true);
        int count = 0;

        target.onLookAway.AddListener(() => count++);
        Reflect.InvokePrivate(target, "Update");
        Reflect.InvokePrivate(target, "Update");

        Assert.AreEqual(2, count);
    }
}
