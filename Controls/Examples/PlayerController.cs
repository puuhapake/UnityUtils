using UnityEngine;
using UnityEngine.InputSystem;


/// <summary>
/// 
/// </summary>

[RequireComponent(typeof(CharacterController))]
public class PlayerController : Controller
{
    [Header("Input Actions")]
    [SerializeField] private InputActionReference move;
    [SerializeField] private InputActionReference look;
    [SerializeField] private InputActionReference jump;
    [SerializeField] private InputActionReference run;

    [Header("Movement Settings")]
    [SerializeField] private float speed = 4f;
    [SerializeField] private float runMultiplier = 1.4f;
    [SerializeField] private float acceleration = 10f;
    [SerializeField] private float gravity = -19.62f;
    [SerializeField] private float jumpHeight = 1.1f;
    [SerializeField] private bool holdJump = false;

    [Header("Camera")]
    [SerializeField] private Transform cameraHolder;
    [SerializeField] private float cameraClampAngle = 90f;
    [SerializeField] private float deadzone = 0.15f;

    [Header("User Settings - Temporary Only!")]
    [SerializeField] private float mouseSensitivity = 1.5f;
    [SerializeField] private float gamepadXSensitivity = 120f;
    [SerializeField] private float gamepadYSensitivity = 120f;
    
    public override Vector3 Position => transform.position;
    public override Quaternion Rotation => transform.rotation;
    public override Transform CameraHolder => cameraHolder;

    private CharacterController controller;
    private Vector2 moveInput;
    private Vector2 lookInput;

    private bool jumped;
    private bool running;
    private bool isUsingGamepad;

    private float xRotation;
    private float ySpeed;

    private Vector3 velocity;

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Awake()
    {
        controller = GetComponent<CharacterController>();

        move.action.performed += context => moveInput = Deadzone(context.ReadValue<Vector2>());
        move.action.canceled += _ => moveInput = Vector2.zero;

        look.action.performed += context =>
        {
            lookInput = context.ReadValue<Vector2>();
            isUsingGamepad = context.control.device is Gamepad;
        };
        look.action.canceled += _ => lookInput = Vector2.zero;

        jump.action.performed += _ => jumped = true;
        jump.action.canceled += _ =>
        {
            if (holdJump)
            {
                jumped = false;
            }
        };

        run.action.performed += _ => running = true;
        run.action.canceled += _ => running = false;
    }

    private void OnDestroy()
    {
        move.action.performed -= _ => { };
        move.action.canceled -= _ => { };
        look.action.performed -= _ => { };
        look.action.canceled -= _ => { };
        jump.action.performed -= _ => { };
        jump.action.canceled -= _ => { };
        run.action.performed -= _ => { };
        run.action.canceled -= _ => { };
    }

    private Vector2 Deadzone(Vector2 input)
    {
        if (input.magnitude < deadzone)
        {
            return Vector2.zero;
        }
        return input.normalized * ((input.magnitude - deadzone) / (1 - deadzone));
    }

    private void Update()
    {
        if (!CanControl)
        {
            return;
        }

        Look();
        Move();
    }

    private void Look()
    {
        Vector2 look = lookInput;

        float xSensitivity = isUsingGamepad
            ? gamepadXSensitivity * Time.deltaTime
            : mouseSensitivity * 0.03f;

        float ySensitivity = isUsingGamepad
            ? gamepadYSensitivity * Time.deltaTime
            : mouseSensitivity * 0.03f;

        look.x *= xSensitivity;
        look.y *= ySensitivity;

        xRotation -= look.y;
        xRotation = Mathf.Clamp(xRotation, -cameraClampAngle, cameraClampAngle);

        cameraHolder.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        transform.Rotate(Vector3.up * look.x);
    }

    private void Move()
    {
        Vector3 inputDirection = (transform.forward * moveInput.y) + (transform.right * moveInput.x);
        float magnitude = moveInput.magnitude;

        float speed = running ? this.speed * runMultiplier : this.speed;
        Vector3 velocity = inputDirection * (speed * magnitude);

        this.velocity = Vector3.Lerp(this.velocity, velocity, acceleration * Time.deltaTime);
        if (controller.isGrounded)
        {
            bool jump = jumped;
            if (jump)
            {
                ySpeed = Mathf.Sqrt(jumpHeight * -2f * gravity);
                if (!holdJump)
                {
                    jumped = false;
                }
            }
            else
            {
                ySpeed = -2f;
            }
        }
        else
        {
            ySpeed += gravity * Time.deltaTime;
        }

        this.velocity.y = ySpeed;
        controller.Move(this.velocity * Time.deltaTime);
    }

    public override void Teleport(Vector3 position, Quaternion rotation)
    {
        controller.enabled = false;
        transform.SetPositionAndRotation(position, rotation);
        controller.enabled = true;

        velocity = Vector3.zero;
        ySpeed = 0f;
    }

    protected override void OnSetControllerActive(bool active)
    {
        if (controller != null)
        {
            controller.enabled = active;
        }
    }
}
