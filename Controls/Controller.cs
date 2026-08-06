using UnityEngine;

using System;


/// <summary>
/// 
/// </summary>

public abstract class Controller : MonoBehaviour
{
    public abstract Vector3 Position { get; }
    public abstract Quaternion Rotation { get; }
    public abstract Transform CameraHolder { get; }

    private int locks = 0;

    public bool CanControl => locks == 0;

    public event Action<bool> OnControlStateChanged;

    public IDisposable LockPlayer()
    {
        locks++;
        bool canControl = CanControl;
        
        OnControlStateChanged?.Invoke(canControl);

        return new Lock(this);
    }

    private void Release()
    {
        if (locks == 0)
        {
            return;
        }

        locks--;
        bool canControl = CanControl;
        OnControlStateChanged?.Invoke(canControl);
    }

    private struct Lock : IDisposable
    {
        private Controller controller;
        private bool disposed;

        public Lock(Controller controller)
        {
            this.controller = controller;
            disposed = false;
        }

        public void Dispose()
        {
            if (disposed || controller == null)
            {
                return;
            }

            disposed = true;
            controller.Release();
        }
    }

    public void Teleport(Transform transform) => Teleport(transform.position, transform.rotation);
    public abstract void Teleport(Vector3 position, Quaternion rotation);

    public void SetEnabled(bool enabled) => OnSetControllerActive(enabled);
    protected virtual void OnSetControllerActive(bool active) { }
}
