using System;
using System.Collections;
using Unity.VisualScripting.Antlr3.Runtime;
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
    public GameObject visuals;
    public GameObject dashInParticle;
    public GameObject dashOutParticle;

    //[Header("Parry Settings")]
    //public float parryDuration = 0.3f;
    //public float parryCooldown = 1.0f;

    [Header("Attack Settings")]
    public float attackLockTime = 1f; // Time stuck in Attack animation
    public float attackCooldown = 2f;

    public float castLockTime = 0.5f; // Time stuck in Cast animation
    public LayerMask groundLayer;

    private PlayerControls _inputActions;
    private CharacterController _controller;
    private Vector2 _moveInput;
    private Vector3 _velocity;

    // State
    private float _lastDashTime;

    //private float _lastParryTime;
    private float _lastAttackTime;
    private float _gravity = -20f;
    private int _preparedSpellIndex = 0; // 0: nothing

    [SerializeField]
    private Animator _animator;

    [SerializeField]
    private Animator _weaponAnimator;

    [SerializeField]
    private GameObject[] _spellPrefabs;

    [SerializeField]
    private Health health;

    [SerializeField]
    private HUDDataSource hudDataSource;

    [SerializeField]
    private DamageHandler damageHandler;

    [SerializeField]
    private Hurtbox hurtbox;

    private enum State
    {
        Idle,
        Chase,
        Attack,
        Cast,
        Dash,
    }

    private State _currentState;

    private State currentState
    {
        get { return _currentState; }
        set
        {
            if (_currentState == value)
                return;
            //Debug.Log($"State changed to: {value}");

            _currentState = value;
            _animator.SetTrigger(Enum.GetName(typeof(State), value));
        }
    }

    private void Awake()
    {
        _controller = GetComponent<CharacterController>();
        _inputActions = new PlayerControls();

        _inputActions.Gameplay.SetSpell1.performed += _ => PrepareSpell(1);
        _inputActions.Gameplay.SetSpell2.performed += _ => PrepareSpell(2);
        _inputActions.Gameplay.SetSpell3.performed += _ => PrepareSpell(3);
        _inputActions.Gameplay.Cancel.performed += _ => CancelSpell();

        _inputActions.Gameplay.DebugMusic.performed += _ =>
        {
            if (MusicManager.Instance.currentState == MusicState.Battle)
                MusicManager.Instance.SwitchToCasual();
            else
                MusicManager.Instance.SwitchToBattle();
        };

        _inputActions.Gameplay.Attack.performed += _ => HandleLeftClick();

        _inputActions.Gameplay.Move.performed += ctx => _moveInput = ctx.ReadValue<Vector2>();
        _inputActions.Gameplay.Move.canceled += ctx => _moveInput = Vector2.zero;

        _inputActions.Gameplay.Dash.performed += _ => TryDash();
#if UNITY_EDITOR
        _inputActions.Misc.Exit.performed += _ => UnityEditor.EditorApplication.isPlaying = false;
#else
        _inputActions.Gameplay.Exit.performed += _ => Application.Quit();
#endif

        health.SetMaxHealth(
            (int)(
                UpgradeManager.Instance.GetUpgradeCoeficient(UpgradeType.MaxHealth)
                * health.MaxHealth
            )
        );
        health.SetHealth(LevelManager.Instance.PlayerHealth);
    }

    private void Start()
    {
        hudDataSource.healthFillLevel = (float)health.CurrentHealth / health.MaxHealth;
        health.HealthChanged += (_) =>
            hudDataSource.healthFillLevel = (float)health.CurrentHealth / health.MaxHealth;
    }

    private void OnEnable()
    {
        health.Died += () => HandleDeath();
        _inputActions.Enable();
    }

    private void OnDisable()
    {
        health.Died -= () => HandleDeath();
        _inputActions.Disable();
    }

    private void Update()
    {
        if (GlobalGameManager.Instance.Paused)
        {
            _inputActions.Gameplay.Disable();
            return;
        }
        else if (!_inputActions.Gameplay.enabled)
        {
            _inputActions.Gameplay.Enable();
        }

        switch (currentState)
        {
            case State.Idle:
            case State.Chase:
                HandleMovement();
                HandleRotation();
                break;

            case State.Attack:
            case State.Cast:
                ApplyGravity();
                break;

            case State.Dash:
                break;
        }

        if (currentState == State.Dash) { }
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

        if (move.sqrMagnitude > 0.01f)
        {
            if (currentState != State.Chase)
                currentState = State.Chase;

            _controller.Move(move * moveSpeed * Time.deltaTime);
        }
        else
        {
            if (currentState == State.Chase)
                currentState = State.Idle;
        }
        ApplyGravity();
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

    private void HandleLeftClick()
    {
        // Can only click if we are currently free to move
        if (currentState != State.Idle && currentState != State.Chase)
            return;

        if (_preparedSpellIndex > 0)
            TryCastSpell();
        else
            TryAttack();
    }

    #region Spell Casting

    private void PrepareSpell(int id)
    {
        if (currentState == State.Idle || currentState == State.Chase)
        {
            _preparedSpellIndex = id;
            // TODO: Add UI feedback for prepared spell
        }
    }

    private void CancelSpell()
    {
        _preparedSpellIndex = 0;
    }

    private void TryCastSpell()
    {
        Vector3? target = GetMouseWorldPosition();
        if (target.HasValue)
        {
            StartCoroutine(CastRoutine(_preparedSpellIndex, target.Value));
        }
    }

    private IEnumerator CastRoutine(int spellId, Vector3 targetPos)
    {
        currentState = State.Cast;

        // Face Target
        Vector3 dir = (targetPos - transform.position).normalized;
        dir.y = 0;
        if (dir != Vector3.zero)
            transform.forward = dir;

        var spellInstance = Instantiate(
            _spellPrefabs[spellId - 1],
            transform.position + Vector3.up,
            transform.rotation
        );
        if (spellInstance.TryGetComponent(out FollowParent followScript))
        {
            followScript.Initialize(transform);
        }
        if (spellInstance.TryGetComponent(out ShieldController shieldScript))
        {
            shieldScript.Initialize(damageHandler, hurtbox);
        }

        _preparedSpellIndex = 0;

        yield return new WaitForSeconds(castLockTime);

        currentState = State.Idle;
    }

    #endregion

    #region Dash

    private void TryDash()
    {
        if (Time.time < _lastDashTime + dashCooldown || currentState == State.Dash)
            return;

        StartCoroutine(DashRoutine());
    }

    private IEnumerator DashRoutine()
    {
        currentState = State.Dash;
        _lastDashTime = Time.time;
        if (dashInParticle != null)
            Instantiate(dashInParticle, transform.position + Vector3.up, Quaternion.identity);
        if (visuals != null)
            visuals.SetActive(false);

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

        if (dashOutParticle != null)
            Instantiate(dashOutParticle, transform.position + Vector3.up, Quaternion.identity);
        if (visuals != null)
            visuals.SetActive(true);

        currentState = State.Idle;
    }

    #endregion

    #region Parry
    /*
    private void TryParry()
    {
        if (
            Time.time < _lastParryTime + parryCooldown
            //|| currentState == State.Parry
            || currentState == State.Dash
        )
            return;

        StartCoroutine(ParryRoutine());
    }

    private IEnumerator ParryRoutine()
    {
        //currentState = State.Parry;
        _lastParryTime = Time.time;

        yield return new WaitForSeconds(parryDuration);

        currentState = State.Idle;
    }

    */
    #endregion
    #region Attack

    private void TryAttack()
    {
        if (Time.time < _lastAttackTime + attackCooldown)
            return;
        StartCoroutine(AttackRoutine());
    }

    private IEnumerator AttackRoutine()
    {
        currentState = State.Attack; // Triggers "Attack" animation
        _weaponAnimator.SetTrigger("AttackTriggered"); // Triggers the attack hitbox animation

        _lastAttackTime = Time.time;
        Debug.Log("Swing Sword!");

        LookAtMouse(); // Snap to target before swinging

        yield return new WaitForSeconds(attackLockTime);

        currentState = State.Idle;
    }

    #endregion

    #region Helpers

    private void LookAtMouse()
    {
        Vector3? mousePos = GetMouseWorldPosition();
        if (mousePos.HasValue)
        {
            Vector3 direction = (mousePos.Value - transform.position);
            direction.y = 0;
            if (direction != Vector3.zero)
                transform.forward = direction;
        }
    }

    private Vector3? GetMouseWorldPosition()
    {
        Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());
        if (Physics.Raycast(ray, out RaycastHit hit, 1000f, groundLayer))
            return hit.point;
        return null;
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

    private void HandleDeath()
    {
        HudManager.Instance.SwitchUpgrade();
        GlobalGameManager.Instance.Paused = true;
    }

    #endregion
}
