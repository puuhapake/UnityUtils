using UnityEngine;
using UnityEngine.InputSystem;


/// <summary>
/// 
/// </summary>

public class CameraSway : MonoBehaviour
{
    [SerializeField] private Controller player;
    [SerializeField] private InputActionReference look;

    [SerializeField] private float sway = 0.006f;
    [SerializeField] private float swayLimit = 0.03f;
    [SerializeField] private float swaySmooth = 9f;
    [SerializeField] private float counterAction = 0.45f;
    [SerializeField] private float rotationSwayMultiplier = 1.35f;
    [SerializeField] private float positionSwayMultiplier = -0.02f;
    [SerializeField] private AnimationCurve swayCurve 
        = AnimationCurve.EaseInOut(0, 0, 1, 1);

    private Vector3 position;
    private Quaternion rotation;
    private Vector2 axis;

    private bool enableSway;

    private void Awake()
    {
        transform.GetLocalPositionAndRotation(out position, out rotation);
    }

    private void OnEnable()
    {
        if (player != null)
        {
            player.OnControlStateChanged += enable =>
            {
                enableSway = enable;
            };
        }
    }

    private void OnDisable()
    {
        if (player != null)
        {
            player.OnControlStateChanged -= _ => { };
        }
    }

    private void Update()
    {
        Vector2 look = this.look.action.ReadValue<Vector2>();
        float mx = look.x * sway;
        float my = look.y * sway;

        float strength = swayCurve.Evaluate(Time.deltaTime * counterAction * axis.magnitude);
        axis = Vector2.MoveTowards(axis, Vector2.zero, strength);
        axis = Vector2.ClampMagnitude(new Vector2(mx, my) + axis, swayLimit);

        float factor = swayCurve.Evaluate(Time.deltaTime * swaySmooth);
        transform.SetLocalPositionAndRotation(
            Vector3.Lerp(
                transform.localPosition,
                (Vector3)axis * positionSwayMultiplier + position,
                factor
            ),
            Quaternion.Slerp(
                transform.localRotation,
                rotation * Quaternion.Euler(Mathf.Rad2Deg * rotationSwayMultiplier * new Vector3(-axis.y, axis.x, 0)),
                swayCurve.Evaluate(Time.deltaTime * swaySmooth)
            )
        );
    }
}
