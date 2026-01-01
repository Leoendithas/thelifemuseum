using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Looking")]
    public Transform playerCamera;
    public float mouseSensitivity = 100f;
    private float xRotation = 0f;

    [Header("Movement")]
    public float moveSpeed = 12f;
    public float gravity = -19.62f;
    private CharacterController controller;
    private Vector3 playerVelocity;

    [Header("Crouching")]
    public float crouchingHeight = 1f;
    public float crouchSpeed = 10f;
    public KeyCode crouchKey = KeyCode.LeftControl;

    private float standingHeight;
    private Vector3 standingCameraPosition;

    // The state variable for our toggle crouch
    private bool isCrouching = false;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;
        standingHeight = controller.height;
        standingCameraPosition = playerCamera.localPosition;
    }

    void Update()
    {
        // Check for the toggle crouch input
        if (Input.GetKeyDown(crouchKey))
        {
            isCrouching = !isCrouching;
        }

        // Call all our handler methods every frame
        HandleMovement();
        HandleLook();
        HandleCrouch();
    }

    // THIS IS THE FULL, CORRECT MOVEMENT LOGIC
    void HandleMovement()
    {
        bool isGrounded = controller.isGrounded;
        
        if (isGrounded && playerVelocity.y < 0)
        {
            playerVelocity.y = -2f; 
        }

        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");
        Vector3 moveInput = transform.right * x + transform.forward * z;

        controller.Move(moveInput * moveSpeed * Time.deltaTime);

        if (!isGrounded)
        {
            playerVelocity.y += gravity * Time.deltaTime;
        }

        controller.Move(playerVelocity * Time.deltaTime);
    }

    // THIS IS THE FULL, CORRECT LOOKING LOGIC
    void HandleLook()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);
        playerCamera.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        transform.Rotate(Vector3.up * mouseX);
    }

    // THIS IS THE FULL, CORRECT CROUCH LOGIC
    void HandleCrouch()
    {
        // Check our state variable, not the keyboard input directly
        if (isCrouching)
        {
            controller.height = Mathf.Lerp(controller.height, crouchingHeight, crouchSpeed * Time.deltaTime);
        }
        else
        {
            // Safety check to prevent standing up if something is above
            if (!Physics.Raycast(transform.position, Vector3.up, standingHeight - crouchingHeight + 0.1f))
            {
                controller.height = Mathf.Lerp(controller.height, standingHeight, crouchSpeed * Time.deltaTime);
            }
        }

        controller.center = new Vector3(0, controller.height / 2, 0);
        playerCamera.localPosition = Vector3.Lerp(playerCamera.localPosition, 
            new Vector3(0, controller.center.y + (standingCameraPosition.y - standingHeight / 2), 0), 
            crouchSpeed * Time.deltaTime);
    }
}