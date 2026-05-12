using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float walkSpeed = 10f;
    [SerializeField] private float sprintSpeed = 10f;
    [SerializeField] private float crouchSpeed = 2.5f;
    [SerializeField] private float groundDrag = 5f;
    [SerializeField] private float airDrag = 2f;

    [Header("Jumping")]
    [SerializeField] private float jumpForce = 5f;
    [SerializeField] private float jumpCooldown = 0.25f;
    [SerializeField] private float airMultiplier = 0.4f;

    [Header("Ground Check")]
    [SerializeField] private float playerHeight = 2f;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float groundDrag_groundCheck = 0.2f;

    [Header("Crouching")]
    [SerializeField] private float crouchHeight = 1f;
    [SerializeField] private float crouchTransitionSpeed = 8f;

    private CharacterController controller;
    private Rigidbody rb;
    private Vector3 velocity = Vector3.zero;
    private float currentSpeed;
    private bool isGrounded;
    private float jumpCooldownTimer;
    private bool isSprinting;
    private bool isCrouching;
    private float targetHeight;
    private float currentHeight;
    private Vector3 raycastOrigin;

    private const float GRAVITY = -9.81f;

    private void OnEnable()
    {
        if (rb == null)
            rb = GetComponent<Rigidbody>();
        if (controller == null)
            controller = GetComponent<CharacterController>();

        currentHeight = playerHeight;
        targetHeight = playerHeight;
    }

    private void Update()
    {
        HandleInput();
        HandleGroundCheck();
        HandleMovement();
        HandleJump();
        ApplyGravity();
        MoveCharacter();

        jumpCooldownTimer -= Time.deltaTime;
    }

    private void HandleInput()
    {
        isSprinting = Keyboard.current.leftShiftKey.isPressed;
        isCrouching = Keyboard.current.leftCtrlKey.isPressed;

        if (isCrouching && !isSprinting)
            targetHeight = crouchHeight;
        else
            targetHeight = playerHeight;

        currentHeight = Mathf.Lerp(currentHeight, targetHeight, crouchTransitionSpeed * Time.deltaTime);

        if (controller != null)
            controller.height = currentHeight;
    }

    private void HandleGroundCheck()
    {
        if (controller != null)
        {
            isGrounded = controller.isGrounded;
        }
        else if (rb != null)
        {
            raycastOrigin = transform.position;
            isGrounded = Physics.Raycast(raycastOrigin, Vector3.down, playerHeight * 0.5f + 0.2f, groundLayer);
        }
    }

    private void HandleMovement()
    {
        float horizontal = 0;
        float vertical = 0;

        if (Keyboard.current.dKey.isPressed) horizontal += 1;
        if (Keyboard.current.aKey.isPressed) horizontal -= 1;
        if (Keyboard.current.wKey.isPressed) vertical += 1;
        if (Keyboard.current.sKey.isPressed) vertical -= 1;

        Vector3 moveDirection = transform.forward * vertical + transform.right * horizontal;

        if (isCrouching && isGrounded)
            currentSpeed = crouchSpeed;
        else if (isSprinting && isGrounded && vertical > 0)
            currentSpeed = sprintSpeed;
        else
            currentSpeed = walkSpeed;

        if (controller != null)
        {
            Vector3 moveVelocity = moveDirection.normalized * currentSpeed;
            float currentDrag = isGrounded ? groundDrag : airDrag;
            moveVelocity *= Mathf.Exp(-currentDrag * Time.deltaTime);

            controller.Move((moveVelocity + velocity) * Time.deltaTime);
        }
        else if (rb != null)
        {
            Vector3 moveVelocity = moveDirection.normalized * currentSpeed;
            float currentDrag = isGrounded ? groundDrag : airDrag;
            velocity.x = moveVelocity.x * Mathf.Exp(-currentDrag * Time.deltaTime);
            velocity.z = moveVelocity.z * Mathf.Exp(-currentDrag * Time.deltaTime);
        }
    }

    private void HandleJump()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame && isGrounded && jumpCooldownTimer <= 0)
        {
            Jump();
            jumpCooldownTimer = jumpCooldown;
        }
    }

    private void Jump()
    {
        velocity.y = Mathf.Sqrt(jumpForce * -2f * GRAVITY);
    }

    private void ApplyGravity()
    {
        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }
        else
        {
            velocity.y += GRAVITY * Time.deltaTime;
        }
    }

    private void MoveCharacter()
    {
        if (controller != null)
        {
            controller.Move(velocity * Time.deltaTime);
        }
        else if (rb != null)
        {
            rb.linearVelocity = new Vector3(velocity.x, rb.linearVelocity.y, velocity.z);
        }
    }

    public bool IsSprinting => isSprinting && isGrounded;
    public bool IsCrouching => isCrouching;
    public bool IsGrounded => isGrounded;
}
