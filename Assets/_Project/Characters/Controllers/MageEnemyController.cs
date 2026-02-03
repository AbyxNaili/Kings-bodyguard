using System;
using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class MageEnemyController : MonoBehaviour
{
    public int soulReward = 5;

    [Header("Settings")]
    public float detectionRange = 15f;
    public float castRange = 8f;
    public float rotationSpeed = 5f;
    public float spellCooldown = 3.0f;
    public float spellLockTime = 3.0f;

    private Transform _player;
    private NavMeshAgent agent;
    private float lastCastTime;

    [SerializeField]
    private Animator _animator;

    [SerializeField]
    private GameObject _spellPrefab;

    [SerializeField]
    private Health health;

    private bool paused = false;

    private enum State
    {
        Idle,
        Chase,
        Attack,
    }

    private State _currentState;

    private State currentState
    {
        get { return _currentState; }
        set
        {
            //if (_currentState == value)
            //    return;
            //Debug.Log($"State changed to: {value}");
            _currentState = value;
            _animator.SetTrigger(Enum.GetName(typeof(State), value));
        }
    }

    void Start()
    {
        agent = GetComponentInParent<NavMeshAgent>();

        agent.updateRotation = false;
        agent.updateUpAxis = false;
        agent.stoppingDistance = castRange - 1f;

        currentState = State.Idle;
    }

    private void OnEnable()
    {
        health.Died += () => HandleDeath();
    }

    private void OnDisable()
    {
        health.Died -= () => HandleDeath();
    }

    void Awake()
    {
        _player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    void Update()
    {
        if (GlobalGameManager.Instance.Paused && !paused)
        {
            paused = true;
            agent.isStopped = true;
        }
        else if (paused && !GlobalGameManager.Instance.Paused)
        {
            paused = false;
            agent.isStopped = false;
        }
        // Run the logic for the current state every frame
        switch (currentState)
        {
            case State.Idle:
                HandleIdle();
                break;
            case State.Chase:
                HandleChase();
                break;
            case State.Attack:
                HandleAttack();
                break;
        }
    }

    void HandleIdle()
    {
        float distance = Vector3.Distance(transform.parent.position, _player.position);
        if (castRange < distance && distance < detectionRange)
        {
            currentState = State.Chase;
        }
        else if (distance <= castRange && Time.time >= lastCastTime + spellCooldown)
        {
            currentState = State.Attack;
        }
        else if (distance < detectionRange)
        {
            FaceTarget();
        }
    }

    void HandleChase()
    {
        agent.isStopped = false;
        agent.SetDestination(_player.position);
        FaceTarget();

        if (agent.velocity.x > 0.1f)
            transform.localScale = new Vector3(1, 1, 1);
        else if (agent.velocity.x < -0.1f)
            transform.localScale = new Vector3(-1, 1, 1);

        float distance = Vector3.Distance(transform.parent.position, _player.position);

        if (distance <= castRange)
        {
            if (Time.time >= lastCastTime + spellCooldown)
                currentState = State.Attack;
            else
                currentState = State.Idle;
        }
        else if (distance > detectionRange * 1.5f)
        {
            currentState = State.Idle;
            agent.isStopped = true;
        }
    }

    void HandleAttack()
    {
        if (Time.time >= lastCastTime + spellCooldown)
        {
            lastCastTime = Time.time;
            agent.isStopped = true;

            StartCoroutine(CastSpell());
        }
    }

    IEnumerator CastSpell()
    {
        yield return new WaitForSeconds(1.0f);
        FaceTargetInstantly();
        Instantiate(_spellPrefab, transform.parent.position + Vector3.up, transform.rotation);
        yield return new WaitForSeconds(spellLockTime - 2.0f);

        float distance = Vector3.Distance(transform.parent.position, _player.position);
        if (distance > castRange)
        {
            currentState = State.Chase;
        }
        else
        {
            currentState = State.Idle;
        }
    }

    void FaceTargetInstantly()
    {
        Vector3 direction = (_player.position - transform.parent.position).normalized;
        direction.y = 0;

        if (direction != Vector3.zero)
        {
            transform.rotation = Quaternion.LookRotation(direction);
        }
    }

    void FaceTarget()
    {
        Vector3 direction = (_player.position - transform.parent.position).normalized;
        direction.y = 0;

        if (direction != Vector3.zero)
        {
            Quaternion lookRotation = Quaternion.LookRotation(direction);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                lookRotation,
                Time.deltaTime * rotationSpeed
            );
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.parent.position, detectionRange);
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.parent.position, castRange);
    }

    void HandleDeath()
    {
        LevelManager.Instance.EnemyKilled();
        GlobalGameManager.Instance.CurrentSouls += soulReward;
        Destroy(transform.parent.gameObject);
    }
}
