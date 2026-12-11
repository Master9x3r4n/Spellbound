using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform cameraTransform; 

    [Header("Movement")]
    [SerializeField] private float speed = 5f;
    [SerializeField] private float smoothTime = 0.05f;   

    [Header("Look")]
    [SerializeField] private float lookSensitivity = 0.1f;
    [SerializeField] private float maxPitch = 85f;

    [Header("Gravity / Jump")]
    [SerializeField] private float gravity = -9.81f;
    [SerializeField] private float gravityMultiplier = 3.0f;
    [SerializeField] private float jumpPower = 5f;
    [SerializeField] private float groundStickForce = -2f; 

    private CharacterController _characterController;

    private Vector2 _moveInput;
    private Vector2 _lookInput;

    private Vector3 _horizontalVelocity;
    private Vector3 _horizontalSmoothVelocity;
    private float _verticalVelocity;
    private float _pitch;
    
    private int _maxAirJumps = 0;
    private int _airJumpsRemaining = 0;

    public static PlayerController Instance { get; private set; }
    private Camera _playerCamera;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        _characterController = GetComponent<CharacterController>();

        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;

        if (cameraTransform != null)
            _playerCamera = cameraTransform.GetComponent<Camera>();
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    private void OnEnable()
    {
        PlayerInputHandler.OnMoveInput += Move;
        PlayerInputHandler.OnLookInput += Look;
        PlayerInputHandler.OnJumpInput += Jump;
        SettingsManager.OnSensitivityChanged += SetMouseSensitivity;
        SettingsManager.OnFovChanged += SetCameraFov;
        
        if (SettingsManager.Instance != null)
        {
            SetMouseSensitivity(SettingsManager.Instance.Sensitivity);
            SetCameraFov(SettingsManager.Instance.FOV);
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void OnDisable()
    {
        PlayerInputHandler.OnMoveInput -= Move;
        PlayerInputHandler.OnLookInput -= Look;
        PlayerInputHandler.OnJumpInput -= Jump;
        SettingsManager.OnSensitivityChanged -= SetMouseSensitivity;
        SettingsManager.OnFovChanged -= SetCameraFov;

        _moveInput = Vector2.zero;
        _lookInput = Vector2.zero;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void Update()
    {
        ApplyLook();
        ApplyGravity();
        ApplyMovement();
    }
    
    public void SetMaxAirJumps(int extraJumps)
    {
        _maxAirJumps = Mathf.Max(0, extraJumps);
        _airJumpsRemaining = _maxAirJumps;
    }

    private void ApplyLook()
    {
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
            _airJumpsRemaining = _maxAirJumps; 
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

        // combined h + v velocity
        var velocity = _horizontalVelocity + Vector3.up * _verticalVelocity;
        _characterController.Move(velocity * Time.deltaTime);
        // Debug.Log($"Wish: {wishDir} | Vel: {velocity} | Pos: {transform.position}");
    }
    
    private void SetMouseSensitivity(float newSensitivity)
    {
        lookSensitivity = newSensitivity;
    }

    private void SetCameraFov(float newFov)
    {
        if (_playerCamera != null)
        {
            _playerCamera.fieldOfView = newFov;
        }
    }

    // Input listeners
    private void Move(Vector2 input)
    {
        _moveInput = input;
    }

    private void Look(Vector2 input)
    {
        _lookInput = input;
    }

    private void Jump()
    {
        if (_characterController.isGrounded)
        {
            _verticalVelocity = jumpPower;
        }
        else if (_airJumpsRemaining > 0)
        {
            _airJumpsRemaining--;
            _verticalVelocity = jumpPower; // Resets vertical speed upward for air jump
            Debug.Log($"[Jump] Mid-air jump used! Remaining: {_airJumpsRemaining}");
        }
    }
    
    
}