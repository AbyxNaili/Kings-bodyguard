using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 12f;
    public float rotationSpeed = 1000f;

    [Header("Dash Settings")]
    public float dashSpeed = 25f;
    public float dashDuration = 0.2f;
    public float dashCooldown = 0.5f;

    [Header("Parry Settings")]
    public float parryDuration = 0.3f;
    public float parryCooldown = 1.0f;

    public bool IsParrying { get; private set; } // Public getter for damage system

    private PlayerControls _inputActions;
    private CharacterController _controller;
    private Vector2 _moveInput;
    private Vector3 _velocity;

    // State
    private bool _isDashing;
    private float _lastDashTime;
    private float _lastParryTime;
    private float _gravity = -20f;

    private void Awake()
    {
        _controller = GetComponent<CharacterController>();
        _inputActions = new PlayerControls();

        _inputActions.Gameplay.Move.performed += ctx => _moveInput = ctx.ReadValue<Vector2>();
        _inputActions.Gameplay.Move.canceled += ctx => _moveInput = Vector2.zero;
        _inputActions.Gameplay.Dash.performed += ctx => TryDash();
        _inputActions.Gameplay.Parry.performed += ctx => TryParry();
    }

    private void OnEnable() => _inputActions.Enable();

    private void OnDisable() => _inputActions.Disable();

    private void Update()
    {
        if (_isDashing) { }
        else if (IsParrying)
        {
            ApplyGravity();
        }
        else
        {
            HandleMovement();
            HandleRotation();
            ApplyGravity();
        }
    }

    private void HandleMovement()
    {
        Vector3 move = new Vector3(_moveInput.x, 0, _moveInput.y);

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

    private void TryDash()
    {
        if (Time.time < _lastDashTime + dashCooldown || _isDashing || IsParrying)
            return;

        StartCoroutine(DashRoutine());
    }

    private IEnumerator DashRoutine()
    {
        _isDashing = true;
        _lastDashTime = Time.time;

        Vector3 dashDir;

        if (_moveInput.sqrMagnitude > 0.1f)
        {
            dashDir = new Vector3(_moveInput.x, 0, _moveInput.y).normalized;
        }
        else
        {
            dashDir = transform.forward;
        }

        float startTime = Time.time;

        while (Time.time < startTime + dashDuration)
        {
            _controller.Move(dashDir * dashSpeed * Time.deltaTime);
            transform.forward = dashDir;
            yield return null;
        }

        _isDashing = false;
    }

    private void TryParry()
    {
        if (Time.time < _lastParryTime + parryCooldown || IsParrying || _isDashing)
            return;

        StartCoroutine(ParryRoutine());
    }

    private IEnumerator ParryRoutine()
    {
        IsParrying = true;
        _lastParryTime = Time.time;

        yield return new WaitForSeconds(parryDuration);

        IsParrying = false;
    }

    private void ApplyGravity()
    {
        if (_controller.isGrounded && _velocity.y < 0)
        {
            _velocity.y = -2f;
        }

        _velocity.y += _gravity * Time.deltaTime;
        _controller.Move(_velocity * Time.deltaTime);
    }
}
