using UnityEngine;
using UnityEngine.Events;


/// <summary>
/// 
/// </summary>
[RequireComponent(typeof(Collider))]
public class TriggerColliderEvent : MonoBehaviour
{
    [SerializeField] private GameObject target;
    [SerializeField] private bool canInvoke = false;

    public UnityEvent onTriggerEnter;
    public UnityEvent onTriggerStay;
    public UnityEvent onTriggerExit;

    public void CanInvoke(bool enable) => canInvoke = enable;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject != target)
        {
            return;
        }

        if (!canInvoke)
        {
            return;
        }

        onTriggerEnter?.Invoke();
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject != target)
        {
            return;
        }

        if (!canInvoke)
        {
            return;
        }

        onTriggerStay?.Invoke();
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject != target)
        {
            return;
        }

        if (!canInvoke)
        {
            return;
        }

        onTriggerExit?.Invoke();
    }
}
