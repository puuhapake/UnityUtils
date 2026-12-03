using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;


/// <summary>
/// 
/// </summary>

public class InputActionEvent : MonoBehaviour
{
    [SerializeField] InputActionReference inputAction;
    [SerializeField] private bool canInvoke;

    public void CanInvoke(bool enable) => canInvoke = enable;

    [Space]
    public UnityEvent OnKeyDown;
    public UnityEvent OnKeyUp;
    public UnityEvent OnKey;

    private void OnEnable()
    {
        if (inputAction == null)
        {
            Log.Error(this, $"OnEnable event failure: input action is null.", Log.Level.Critical);
            return;
        }

        inputAction.action.performed += Action_performed;
        inputAction.action.canceled += Action_canceled;
        inputAction.action.started += Action_started;
    }

    private void OnDisable()
    {
        if (inputAction == null)
        {
            return;
        }

        inputAction.action.performed -= Action_performed;
        inputAction.action.canceled -= Action_canceled;
        inputAction.action.started -= Action_started;
    }

    private void Action_started(InputAction.CallbackContext obj)
    {
        if (!canInvoke)
        {
            return;
        }

        OnKeyDown?.Invoke();
    }

    private void Action_canceled(InputAction.CallbackContext obj)
    {
        if (!canInvoke)
        {
            return;
        }

        OnKeyUp?.Invoke();
    }

    private void Action_performed(InputAction.CallbackContext obj)
    {
        if (!canInvoke)
        {
            return;
        }

        OnKey?.Invoke();
    }
}
