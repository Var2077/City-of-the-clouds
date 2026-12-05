using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Camera")]
    public Transform playerCamera;
    public float mouseSensitivity = 2f;
    public float cameraLimit = 85f;

    [Header("Movement Speeds")]
    public float walkSpeed = 4f;
    public float runSpeed = 5.5f;
    public float sprintSpeed = 8f;

    [Header("Movement Smoothness")]
    public float acceleration = 12f;
    public float deceleration = 16f;

    [Header("Jumping")]
    public float jumpHeight = 1.5f;
    public float gravity = -20f;

    private CharacterController controller;

    private float cameraPitch;
    private float verticalVelocity;

    private Vector3 currentMovement;

    private void Start()
    {
        controller = GetComponent<CharacterController>();
        if (playerCamera == null)
        {
            Camera cam = GetComponentInChildren<Camera>();
            if (cam != null)
            playerCamera = cam.transform;
        }
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        HandleCamera();
        HandleMovement();
    }

    private void HandleCamera()
    {
        if (playerCamera == null)
        return;

        if (Cursor.lockState != CursorLockMode.Locked)
        return;

        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        transform.Rotate(Vector3.up * mouseX);

        cameraPitch -= mouseY;
        cameraPitch = Mathf.Clamp(
            cameraPitch,
            -cameraLimit,
            cameraLimit
        );

        playerCamera.localRotation = Quaternion.Euler(cameraPitch, 0f, 0f);
    }

    private void HandleMovement()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");

        Vector3 inputDirection = transform.right * x + transform.forward * z;

        inputDirection = Vector3.ClampMagnitude(
            inputDirection,
            1f
        );

        bool isMoving = inputDirection.magnitude > 0.1f;

        bool isSprinting = Input.GetKey(KeyCode.LeftShift) && isMoving;

        bool isRunning = Input.GetKey(KeyCode.LeftControl) && isMoving;

        float targetSpeed = walkSpeed;

        if (isRunning)
        targetSpeed = runSpeed;

        if (isSprinting)
        targetSpeed = sprintSpeed;

        Vector3 targetMovement = inputDirection * targetSpeed;

        float smoothSpeed = isMoving
        ? acceleration
        : deceleration;

        currentMovement = Vector3.MoveTowards(
            currentMovement,
            targetMovement,
            smoothSpeed * Time.deltaTime
        );

        if (controller.isGrounded && verticalVelocity < 0f)
        {
            verticalVelocity = -2f;
        }

        if (controller.isGrounded && 
        Input.GetKeyDown(KeyCode.Space))
        {
            verticalVelocity = Mathf.Sqrt(
            jumpHeight * -2f * gravity
            );
        }

        verticalVelocity += gravity * Time.deltaTime;

        Vector3 finalVelocity = currentMovement + Vector3.up * verticalVelocity;

        controller.Move(finalVelocity * Time.deltaTime);
    }

    private void OnDisable()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}