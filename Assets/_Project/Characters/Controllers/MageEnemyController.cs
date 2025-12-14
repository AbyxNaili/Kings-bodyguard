using System;
using UnityEngine;
using UnityEngine.AI;

public class MageEnemyController : MonoBehaviour
{
    [Header("Settings")]
    public float detectionRange = 15f;
    public float castRange = 8f;
    public float rotationSpeed = 5f;
    public float spellCooldown = 3.0f;

    private Transform _player;
    private NavMeshAgent agent;
    private float lastCastTime;

    [SerializeField]
    private Animator _animator;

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
            _currentState = value;
            _animator.SetTrigger(Enum.GetName(typeof(State), value));
        }
    }

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        agent.updateRotation = false;
        agent.updateUpAxis = false;
        agent.stoppingDistance = castRange - 1f;

        currentState = State.Idle;
    }

    void Awake()
    {
        _player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    void Update()
    {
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
        float distance = Vector3.Distance(transform.position, _player.position);
        if (distance < detectionRange)
        {
            currentState = State.Chase;
        }
    }

    void HandleChase()
    {
        agent.isStopped = false;
        agent.SetDestination(_player.position);
        FaceTarget();

        float distance = Vector3.Distance(transform.position, _player.position);

        if (distance <= castRange)
        {
            currentState = State.Attack;
            agent.isStopped = true;
            agent.ResetPath();
        }

        if (distance > detectionRange * 1.5f)
        {
            currentState = State.Idle;
        }
    }

    void HandleAttack()
    {
        FaceTarget();

        float distance = Vector3.Distance(transform.position, _player.position);

        if (distance > castRange)
        {
            currentState = State.Chase;
            return;
        }

        if (Time.time >= lastCastTime + spellCooldown)
        {
            CastSpell();
            lastCastTime = Time.time;
        }
    }

    void CastSpell()
    {
        Debug.Log("Cast Spell!");
    }

    void FaceTarget()
    {
        Vector3 direction = (_player.position - transform.position).normalized;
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
        Gizmos.DrawWireSphere(transform.position, detectionRange);
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, castRange);
    }
}
