using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform cameraTransform; // Child camera at eye height

    [Header("Movement")]
    [SerializeField] private float speed = 5f;
    [SerializeField] private float smoothTime = 0.05f;   // Horizontal acceleration smoothing

    [Header("Look")]
    [SerializeField] private float lookSensitivity = 0.1f;
    [SerializeField] private float maxPitch = 85f;

    [Header("Gravity / Jump")]
    [SerializeField] private float gravity = -9.81f;
    [SerializeField] private float gravityMultiplier = 3.0f;
    [SerializeField] private float jumpPower = 5f;
    [SerializeField] private float groundStickForce = -2f; // Keeps you glued to stairs/slopes

    private CharacterController _characterController;

    private Vector2 _moveInput;
    private Vector2 _lookInput;

    private Vector3 _horizontalVelocity;
    private Vector3 _horizontalSmoothVelocity;
    private float _verticalVelocity;
    private float _pitch;

    private void Awake()
    {
        _characterController = GetComponent<CharacterController>();

        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;
    }

    private void OnEnable()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void OnDisable()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void Update()
    {
        ApplyLook();
        ApplyGravity();
        ApplyMovement();
    }

    private void ApplyLook()
    {
        // Mouse delta is already per-frame, so no Time.deltaTime here
        var look = _lookInput * lookSensitivity;

        // Yaw turns the body, pitch tilts only the camera
        transform.Rotate(Vector3.up * look.x);

        _pitch = Mathf.Clamp(_pitch - look.y, -maxPitch, maxPitch);
        cameraTransform.localRotation = Quaternion.Euler(_pitch, 0f, 0f);
    }

    private void ApplyGravity()
    {
        if (_characterController.isGrounded && _verticalVelocity < 0f)
        {
            _verticalVelocity = groundStickForce;
        }
        else
        {
            _verticalVelocity += gravity * gravityMultiplier * Time.deltaTime;
        }
    }

    private void ApplyMovement()
    {
        // Move relative to where the player is facing
        var wishDir = transform.right * _moveInput.x + transform.forward * _moveInput.y;
        wishDir = Vector3.ClampMagnitude(wishDir, 1f);

        _horizontalVelocity = Vector3.SmoothDamp(
            _horizontalVelocity,
            wishDir * speed,
            ref _horizontalSmoothVelocity,
            smoothTime);

        // Horizontal and vertical are kept separate and combined only here
        var velocity = _horizontalVelocity + Vector3.up * _verticalVelocity;
        _characterController.Move(velocity * Time.deltaTime);
    }

    // --- Input callbacks (hook these up in PlayerInput, same as before) ---

    public void Move(InputAction.CallbackContext context)
    {
        _moveInput = context.ReadValue<Vector2>();
    }

    public void Look(InputAction.CallbackContext context)
    {
        _lookInput = context.ReadValue<Vector2>();
    }

    public void Jump(InputAction.CallbackContext context)
    {
        if (!context.started) return;
        if (!_characterController.isGrounded) return;

        // Set, don't add: otherwise the ground stick force eats part of the jump
        _verticalVelocity = jumpPower;
    }
}