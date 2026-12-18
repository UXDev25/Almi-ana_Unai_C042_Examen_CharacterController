using System;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float walkSpeed = 2f;
    [SerializeField] private float runSpeed = 5f;
    [SerializeField] private float crouchSpeed = 1.2f;
    [SerializeField] private float rotationSpeed = 10f;

    [Header("Jump and gravity")]
    [SerializeField] private float jumpHeight = 1.2f;
    [SerializeField] private float gravity = -9.81f;
    [SerializeField] private float jumpDelay = 0.2f; 

    [Header("Crouch")]
    [SerializeField] private float crouchHeight = 1.2f;

    [Header("References")]
    [SerializeField] private PlayerInputHandler input;
    [SerializeField] private Transform cameraTransform; 

    private CharacterController controller;
    private float verticalVelocity;
    private float standingHeight;
    private float jumpTimer = -1f;

    public float CurrentSpeed { get; private set; }
    public bool IsCrouching { get; private set; }
    public bool IsGrounded => controller.isGrounded;
    public float VerticalVelocity => verticalVelocity;

    public event Action JumpStarted;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        standingHeight = controller.height;
    }

    private void OnEnable()
    {
        input.JumpPressed += OnJumpPressed;
        input.CrouchPressed += OnCrouchPressed;
    }

    private void OnDisable()
    {
        input.JumpPressed -= OnJumpPressed;
        input.CrouchPressed -= OnCrouchPressed;
    }

    private void Update()
    {
        Vector3 moveDirection = GetMoveDirection();
        float targetSpeed = GetTargetSpeed();

		// TODO
		CurrentSpeed = targetSpeed * moveDirection.magnitude;

        RotateTowards(moveDirection);
		UpdateJumpPreparation();
		ApplyGravity();
		
        
		// TODO
		Vector3 velocity = moveDirection * targetSpeed;
        velocity.y = verticalVelocity;
        controller.Move(velocity * Time.deltaTime);
        print(IsGrounded + ", VSpeed: " + verticalVelocity + ", Velocity: " + velocity);
    }

    private Vector3 GetMoveDirection()
    {
        Vector2 moveInput = input.MoveInput;
        moveInput.Normalize();

        // TODO
        Vector3 forward = cameraTransform.forward;
        forward.y = 0f;
        forward.Normalize();

        Vector3 right = cameraTransform.right;
        right.y = 0f;
        right.Normalize();
        Vector3 direction = forward * moveInput.y + right * moveInput.x;
        return Vector3.ClampMagnitude(direction, 1);
    }

    private float GetTargetSpeed()
    {
        // TODO
        if (IsCrouching) return crouchSpeed;
        if (input.SprintHeld) return runSpeed;
        return walkSpeed;
    }

    private void RotateTowards(Vector3 direction)
    {
        // TODO
        if (direction == Vector3.zero) return;

        Quaternion lookDir = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(transform.rotation, lookDir, rotationSpeed * Time.deltaTime);
    }

    private void OnJumpPressed()
    {
        // TODO
        if (!IsGrounded || IsCrouching || jumpTimer > 0) return;
        jumpTimer = jumpDelay;
        JumpStarted?.Invoke();
    }

    private void UpdateJumpPreparation()
    {
        // TODO
        if (jumpTimer < 0) return;

        jumpTimer -= Time.deltaTime;

        if (jumpTimer < 0) 
        {
			verticalVelocity = Mathf.Sqrt(-2f * gravity * jumpHeight);
            print("AtJump: " + verticalVelocity);
			
		}
    }

    private void ApplyGravity()
    {
        if (IsGrounded && verticalVelocity <= 0)
        {
            verticalVelocity = -2f;
            return;
        }

        verticalVelocity += gravity * Time.deltaTime;
    }

    private void OnCrouchPressed()
    {
        // TODO
        if (!IsGrounded || input.SprintHeld) return;

        IsCrouching = !IsCrouching;
        controller.height = IsCrouching ? crouchHeight : standingHeight;
        controller.center = new Vector3(0, controller.height / 2, 0);
    }
}
