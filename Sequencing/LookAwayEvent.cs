using UnityEngine;
using UnityEngine.Events;


[RequireComponent(typeof(Renderer))]
public class LookAwayEvent : MonoBehaviour
{
    [SerializeField] private bool canInvoke;
    [SerializeField] private bool continuous;
    [SerializeField] private Camera playerCamera;

    [Space] public UnityEvent onLookAway;

#pragma warning disable CS0108
    private Renderer renderer;
#pragma warning restore CS0108
    
    private void Awake()
    {
        renderer = GetComponent<Renderer>();
    }

    public void CanInvoke(bool enable) => canInvoke = enable;

    private void Update()
    {
        if (!canInvoke)
        {
            return;
        }

        if (playerCamera == null || renderer == null)
        {
            return;
        }

        if (GeometryUtility.TestPlanesAABB(
            GeometryUtility.CalculateFrustumPlanes(playerCamera), 
            renderer.bounds))
        {
            return;
        }

        canInvoke = continuous;
        onLookAway?.Invoke();
    }
}
