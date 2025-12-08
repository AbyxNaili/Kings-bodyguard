using UnityEngine;
using UnityEngine.AI;

public class Enemy1Controller : MonoBehaviour
{
    [Header("Settings")]
    public Transform player; // Drag your player here
    public float detectionRange = 10f; // How far enemy can see
    public float attackRange = 2f; // How close to stop and hit
    public float attackCooldown = 1.5f; // Seconds between hits

    // State Variables
    private NavMeshAgent agent;
    private float lastAttackTime;

    // The simplified Brain
    private enum State
    {
        Idle,
        Chase,
        Attack,
    }

    private State currentState;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        // 2.5D FIX: Prevent the agent from rotating the 3D model weirdly
        // We will handle facing direction manually if needed.
        agent.updateRotation = false;
        agent.updateUpAxis = false; // ONLY use this if you are using NavMeshPlus (2D mode)

        currentState = State.Idle;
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
        // Logic: Search for player
        float distance = Vector3.Distance(transform.position, player.position);
        if (distance < detectionRange)
        {
            currentState = State.Chase;
        }
    }

    void HandleChase()
    {
        // Logic: Move
        agent.isStopped = false;
        agent.SetDestination(player.position);

        // Logic: Face the movement direction (Simple 2.5D Flip)
        if (agent.velocity.x > 0.1f)
            transform.localScale = new Vector3(1, 1, 1);
        else if (agent.velocity.x < -0.1f)
            transform.localScale = new Vector3(-1, 1, 1);

        // Logic: Check distance
        float distance = Vector3.Distance(transform.position, player.position);

        if (distance <= attackRange)
        {
            currentState = State.Attack;
        }
        else if (distance > detectionRange * 1.5f) // Player ran away far
        {
            currentState = State.Idle;
            agent.isStopped = true;
        }
    }

    void HandleAttack()
    {
        // Logic: Stop moving
        agent.isStopped = true;

        // Logic: Attack cooldown
        if (Time.time > lastAttackTime + attackCooldown)
        {
            PerformAttack();
            lastAttackTime = Time.time;
        }

        // Logic: If player moves out of range, chase again
        float distance = Vector3.Distance(transform.position, player.position);
        if (distance > attackRange)
        {
            currentState = State.Chase;
        }
    }

    void PerformAttack()
    {
        Debug.Log("Attack performed!");
        // Add your animation trigger here:
        // animator.SetTrigger("Attack");
    }

    // Visual debugging to see ranges in the Scene view
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
