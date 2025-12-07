using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 12f;
    public float rotationSpeed = 1000f;
    public float gravity = -9.81f;

    private PlayerControls _inputActions;
    private CharacterController _controller;
    private Vector2 _moveInput;
    private Vector3 _velocity; // Used for gravity

    private void Awake()
    {
        _controller = GetComponent<CharacterController>();
        _inputActions = new PlayerControls();

        _inputActions.Gameplay.Move.performed += ctx => _moveInput = ctx.ReadValue<Vector2>();
        _inputActions.Gameplay.Move.canceled += ctx => _moveInput = Vector2.zero;
    }

    private void OnEnable() => _inputActions.Enable();

    private void OnDisable() => _inputActions.Disable();

    private void Update()
    {
        HandleMovement();
        HandleRotation();
        ApplyGravity();
    }

    private void HandleMovement()
    {
        // 1. Get input direction
        Vector3 move = new Vector3(_moveInput.x, 0, _moveInput.y);

        // 2. Move the controller directly
        // The CharacterController handles collisions automatically
        _controller.Move(move * moveSpeed * Time.deltaTime);
    }

    private void HandleRotation()
    {
        if (_moveInput.sqrMagnitude > 0.1f)
        {
            Vector3 targetDirection = new Vector3(_moveInput.x, 0, _moveInput.y);
            Quaternion targetRotation = Quaternion.LookRotation(targetDirection, Vector3.up);
            transform.rotation = Quaternion.RotateTowards(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );
        }
    }

    private void ApplyGravity()
    {
        // Simple gravity check
        if (_controller.isGrounded && _velocity.y < 0)
        {
            _velocity.y = -2f; // Small downward force to keep stuck to floor
        }

        _velocity.y += gravity * Time.deltaTime;
        _controller.Move(_velocity * Time.deltaTime);
    }
}
