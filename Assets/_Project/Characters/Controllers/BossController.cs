using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

[RequireComponent(typeof(NavMeshAgent), typeof(Animator))]
public class BossController : MonoBehaviour
{
    public enum State
    {
        Idle,
        Chase,
        Attacking,
    }

    public State currentState = State.Idle;

    [Header("Animators")]
    public Animator anim;
    public Animator weaponAnim;

    [Header("Settings")]
    public float detectionRange = 20f;
    public float meleeRange = 5f;
    public float rangedRange = 12f;
    public float globalCooldown = 1.5f;
    public float rotationSpeed = 5f;

    [Header("Attack Timings")]
    // Time from start of animation until the damage/projectile should happen
    public float smashImpactTime = 0.8f;
    public float slashImpactTime = 1f;
    public float throwSpawnTime = 0.6f;
    public float castSpawnTime = 1.0f;

    // Total time the boss is stuck in the animation
    public float smashTotalDuration = 2.0f;
    public float slashTotalDuration = 1.5f;
    public float throwTotalDuration = 1.8f;
    public float castTotalDuration = 2.5f;

    [Header("Prefabs & References")]
    public Transform player;
    public Transform handPosition; // Where projectiles spawn
    public GameObject rockPrefab; // For Throw
    public GameObject spellPrefab; // For Cast

    [SerializeField]
    private Health health;

    private NavMeshAgent agent;
    private float readyToAttackTime; // Replaces lastAttackTime for cleaner logic
    private bool paused = false;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        anim = GetComponent<Animator>();

        // Disable auto-braking for smoother movement, but stop exactly when attacking
        agent.autoBraking = false;

        if (player == null)
            player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    private void OnEnable()
    {
        health.Died += () => HandleDeath();
    }

    private void OnDisable()
    {
        health.Died -= () => HandleDeath();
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

        // Sync Animation Speed
        //anim.SetFloat("Speed", agent.velocity.magnitude);

        // State Machine
        switch (currentState)
        {
            case State.Idle:
                HandleIdle();
                break;
            case State.Chase:
                HandleChase();
                break;
            case State.Attacking:
                // Do nothing. The Coroutine controls this state.
                // We just rotate to face the player so we don't miss.
                FaceTarget();
                break;
        }
    }

    // --- State Logic ---

    void HandleIdle()
    {
        float distance = Vector3.Distance(transform.position, player.position);

        // If player is seen, start chasing
        if (
            (distance < detectionRange && Time.time >= readyToAttackTime)
            || (distance < detectionRange && distance > meleeRange && Time.time < readyToAttackTime)
        )
        {
            currentState = State.Chase;
            anim.SetTrigger("Chase");
        }
    }

    void HandleChase()
    {
        float distance = Vector3.Distance(transform.position, player.position);

        // Always keep moving towards player in Chase state
        if (distance > meleeRange)
        {
            agent.isStopped = false;
            agent.SetDestination(player.position);
        }
        else
        {
            anim.SetTrigger("Idle");
            currentState = State.Idle;
        }

        // Only try to make a decision if our cooldown is ready
        if (Time.time >= readyToAttackTime)
        {
            // PRIORITY 1: Melee (Always take if in range)
            if (distance <= meleeRange)
            {
                // 50/50 Chance for Smash or Slash
                if (Random.value > 0.5f)
                    StartCoroutine(
                        MeleeAttackRoutine("Smash", smashImpactTime, smashTotalDuration)
                    );
                else
                    StartCoroutine(
                        MeleeAttackRoutine("Slash", slashImpactTime, slashTotalDuration)
                    );
            }
            // PRIORITY 2: Ranged (Only if NOT in melee range)
            else if (distance <= rangedRange)
            {
                // DECISION MOMENT:
                // We pick a random number ONCE.
                // 40% chance to attack, 60% chance to ignore and keep running closer.
                bool shouldAttack = Random.value > 0.6f;

                if (shouldAttack)
                {
                    StartCoroutine(
                        ProjectileAttackRoutine(
                            "Throw",
                            rockPrefab,
                            throwSpawnTime,
                            throwTotalDuration
                        )
                    );
                }
                else
                {
                    // If we decided NOT to attack, we don't want to check again next frame.
                    // We add a small "decision delay" (e.g., 0.5s) so he commits to running for a bit.
                    readyToAttackTime = Time.time + 0.5f;
                }
            }
        }
    }

    void HandleCooldown()
    {
        agent.isStopped = true;
        FaceTarget();

        if (Time.time >= readyToAttackTime)
        {
            currentState = State.Chase;
        }
    }

    // --- Specific Attack Coroutines ---

    IEnumerator MeleeAttackRoutine(string trigger, float impactDelay, float totalDuration)
    {
        // 1. Setup
        currentState = State.Attacking;
        agent.isStopped = true;
        agent.velocity = Vector3.zero;
        anim.SetTrigger(trigger);

        weaponAnim.SetBool("AttackActive", true); // Triggers the attack hitbox animation
        yield return new WaitForSeconds(impactDelay);

        weaponAnim.SetBool("AttackActive", false); // Stops the attack hitbox animation

        yield return new WaitForSeconds(totalDuration - impactDelay);

        // 5. Finish
        EndAttack(globalCooldown);
    }

    IEnumerator ProjectileAttackRoutine(
        string trigger,
        GameObject projectilePrefab,
        float spawnDelay,
        float totalDuration
    )
    {
        // 1. Setup
        currentState = State.Attacking;
        agent.isStopped = true;
        agent.velocity = Vector3.zero;
        anim.SetTrigger(trigger);

        // 2. Wait for the "Throw" moment (e.g. hand goes forward)
        yield return new WaitForSeconds(spawnDelay);

        // 3. EXECUTE PROJECTILE LOGIC
        if (projectilePrefab != null && handPosition != null)
        {
            var rock = Instantiate(projectilePrefab, handPosition.position, transform.rotation);
            var rockScript = rock.GetComponent<RockController>();
            rockScript.SetTarget(player.position);
        }

        // 4. Wait for the rest of the animation
        yield return new WaitForSeconds(totalDuration - spawnDelay);

        // 5. Finish
        // For Ranged attacks, we might want a shorter cooldown so he resumes chasing faster
        EndAttack(globalCooldown);
    }

    void EndAttack(float cooldown)
    {
        readyToAttackTime = Time.time + cooldown;
        currentState = State.Chase;
        anim.SetTrigger("Chase");
    }

    void FaceTarget()
    {
        Vector3 direction = (player.position - transform.position).normalized;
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
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, meleeRange);
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, rangedRange);
    }

    void HandleDeath()
    {
        GlobalGameManager.Instance.Paused = true;
        // TODO: Win screen
    }
}
