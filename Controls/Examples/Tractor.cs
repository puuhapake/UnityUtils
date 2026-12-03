using System.Collections;
using UnityEngine.InputSystem;
using UnityEngine;

/// <summary>
/// 
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class Tractor : MonoBehaviour
{
    [SerializeField] private InputManager input;
    [SerializeField] private Transform cam;
    //[SerializeField] private UIFader inputPrompt;
    //[SerializeField] private AudioFader music, tractor;
    [Space]
    [SerializeField] private float moveSpeed = 10f;
    [SerializeField] private float turnSpeed = 5f;
    [Space]
    [SerializeField] private Vector3 minBounds, maxBounds;
    [SerializeField] private float sceneTime = 196f;

    private float xRotation = 0f, yRotation = 0f;
    private Rigidbody rb;
    private Vector2 moveInput;
    private Vector2 lookInput;
    private float deadzone = 0.1f;
    private bool isUsingGamepad;
    private bool hasDetectedInput;
    //private PlayerControls controls;

    private int _tracker = 0;

    private IEnumerator Start()
    {
        _tracker = GameObject.FindGameObjectsWithTag("Harvestable").Length - 420;
        yield return new WaitForSeconds(8f);
        yield return new WaitForSeconds(sceneTime);
        //tractor.FadeOut();
        //music.FadeOut();
        //SceneFader.Instance.LoadNextScene();
    }

    private void Awake()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
        //controls = input.GetInput();

        //controls.Player.Move.performed += _ => moveInput = Deadzone(_.ReadValue<Vector2>());
        //controls.Player.Move.canceled += _ => moveInput = Vector2.zero;

        //controls.Player.Look.performed += _ =>
        //{
        //    lookInput = _.ReadValue<Vector2>();
        //    isUsingGamepad = _.control.device is Gamepad;
        //};
        //controls.Player.Look.canceled += _ => lookInput = Vector2.zero;

        rb = GetComponent<Rigidbody>();
    }

    private void OnEnable() => input.Enable();
    private void OnDisable() => input.Disable();

    private Vector2 Deadzone(Vector2 input)
    {
        if (input.magnitude < deadzone)
            return Vector2.zero;

        if (!hasDetectedInput)
        {
            hasDetectedInput = true;
            //inputPrompt.FadeOut(delay: 3f, fadeTime: 1.5f);
        }

        float normal = (input.magnitude - deadzone) / (1 - deadzone);
        return input.normalized * normal;
    }

    private void Update()
    {
        Vector2 look = lookInput;

        if (isUsingGamepad)
        {
            //look.x *= UserSettings.GamepadXSensitivity * Time.deltaTime;
            //look.y *= UserSettings.GamepadYSensitivity * Time.deltaTime;
        }
        else
        {
            //look.x *= UserSettings.MouseSensitivity / 20f;
            //look.y *= UserSettings.MouseSensitivity / 20f;
        }

        xRotation -= look.y;
        yRotation += look.x;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        cam.localRotation = Quaternion.Euler(xRotation, yRotation, 0f);
    }

    private void FixedUpdate()
    {
        Vector3 forward = moveSpeed * Time.fixedDeltaTime * transform.forward;
        Vector3 pos = transform.position;
        pos.x += forward.x; pos.y += forward.y; pos.z += forward.z;

        pos.x = Mathf.Clamp(pos.x, minBounds.x, maxBounds.x);
        pos.y = Mathf.Clamp(pos.y, minBounds.y, maxBounds.y);
        pos.z = Mathf.Clamp(pos.z, minBounds.z, maxBounds.z);
        rb.MovePosition(pos);

        if (moveInput.x == 0f)
            return;

        float turn = moveInput.x * turnSpeed * Time.fixedDeltaTime;
        rb.MoveRotation(rb.rotation * Quaternion.Euler(0f, turn, 0f));
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Harvestable"))
            return;

        _tracker--;
        Destroy(other.gameObject);
        
        if (_tracker >= 4)
            return;
        
        Debug.Log("Player has harvested all the wheat!");
        // If there's an achievement system later, this is the place to add a wheat-harvesting achievement.
        //tractor.FadeOut();
        //music.FadeOut();
        //SceneFader.Instance.LoadNextScene();
    }
}