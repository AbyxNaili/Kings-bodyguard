using System;
using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class MeleeEnemyController : MonoBehaviour
{
    [Header("Settings")]
    public int soulReward = 3;
    public float detectionRange = 10f;
    public float attackRange = 2f;
    public float attackCooldown = 1.5f;
    public float attackLockTime = 1f;
    public float rotationSpeed = 5f;

    private Transform _player;
    private NavMeshAgent agent;
    private float lastAttackTime;

    [SerializeField]
    private Animator _animator;

    [SerializeField]
    private Animator _weaponAnimator;

    [SerializeField]
    private Health health;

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

        agent.updateUpAxis = false;

        currentState = State.Idle;
    }

    void Awake()
    {
        _player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    private void OnEnable()
    {
        health.Died += () => HandleDeath();
    }

    private void OnDisable()
    {
        health.Died -= () => HandleDeath();
    }

    private bool paused = false;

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
        if (paused)
            return;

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
        if (attackRange < distance && distance < detectionRange)
        {
            currentState = State.Chase;
        }
        else if (distance <= attackRange && Time.time > lastAttackTime + attackCooldown)
        {
            currentState = State.Attack;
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

        if (distance <= attackRange)
        {
            if (Time.time > lastAttackTime + attackCooldown)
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
        if (Time.time > lastAttackTime + attackCooldown)
        {
            lastAttackTime = Time.time;
            agent.isStopped = true;

            FaceTarget();
            StartCoroutine(PerformAttack());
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

    IEnumerator PerformAttack()
    {
        //Debug.Log("Attack performed!");
        _weaponAnimator.SetBool("AttackActive", true); // Triggers the attack hitbox animation
        yield return new WaitForSeconds(attackLockTime);

        _weaponAnimator.SetBool("AttackActive", false); // Stops the attack hitbox animation

        float distance = Vector3.Distance(transform.parent.position, _player.position);
        if (distance > attackRange)
        {
            currentState = State.Chase;
        }
        else
        {
            currentState = State.Idle;
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        //Gizmos.DrawWireSphere(transform.parent.position, detectionRange);
        Gizmos.color = Color.red;
        //Gizmos.DrawWireSphere(transform.parent.position, attackRange);
    }

    void HandleDeath()
    {
        LevelManager.Instance.EnemyKilled();
        GlobalGameManager.Instance.CurrentSouls += soulReward;
        Destroy(transform.parent.gameObject);
    }
}
