using UnityEngine;
using UnityEngine.Events;


/// <summary>
/// 
/// </summary>

public class LookingAtEvent : MonoBehaviour
{
    [SerializeField] private Transform playerCamera = default;

    [Range(0f, 1f)]
    [SerializeField] private float lookThreshold = 0.75f;
    [SerializeField] private float distanceLimit = 10f;
    [SerializeField] private bool canInvoke = false;
    [SerializeField] private bool continuous = false;

    [Space]
    public UnityEvent onPlayerLook = default;

    public void CanInvoke(bool enable) => canInvoke = enable;

    private void Update()
    {
        if (!canInvoke)
        {
            return;
        }

        if (playerCamera == null)
        {
            Log.Warn(this, "No player camera found.");
            return;
        }

        float distance = Vector3.Distance(transform.position, playerCamera.position);
        if (distance > distanceLimit)
        {
            return;
        }

        Vector3 direction = (transform.position - playerCamera.position).normalized;
        float dot = Vector3.Dot(playerCamera.forward, direction);

        if (dot < lookThreshold)
        {
            return;
        }

        canInvoke = continuous;
        onPlayerLook?.Invoke();
    }
}
