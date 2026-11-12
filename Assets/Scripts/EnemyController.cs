using UnityEngine;
using UnityEngine.AI;

public class EnemyController : MonoBehaviour, IDamageable
{
    [Header("Stats")]
    [SerializeField] private float maxHealth = 100f;
    private float currentHealth;

    [Header("AI & Movement")]
    [SerializeField] private NavMeshAgent agent;
    [SerializeField] private Transform playerTransform;
    [SerializeField] private float chaseRange = 10f;

    [Header("Wandering Settings")]
    [SerializeField] private float wanderRadius = 7f;   // How far they can roam from their current spot
    [SerializeField] private float wanderTimer = 4f;   // How often they pick a new spot to walk to
    private float timer;

    [Header("References & Animations")]
    [SerializeField] private Animator animator;
    [SerializeField] private string hitAnimationTrigger = "Hit";
    [SerializeField] private string deathAnimationTrigger = "Death";

    private bool isDead = false;

    private void Awake()
    {
        currentHealth = maxHealth;
        if (agent == null) agent = GetComponent<NavMeshAgent>();
        if (animator == null) animator = GetComponent<Animator>();

        if (playerTransform == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null) playerTransform = player.transform;
        }

        timer = wanderTimer; // Initialize timer so they pick a spot right away
    }

    private void Update()
    {
        if (isDead || playerTransform == null) return;

        float distanceToPlayer = Vector3.Distance(transform.position, playerTransform.position);

        if (distanceToPlayer <= chaseRange)
        {
            // --- CHASE STATE ---
            agent.SetDestination(playerTransform.position);
            agent.isStopped = false;
        }
        else
        {
            // --- WANDER STATE ---
            timer += Time.deltaTime;
            if (timer >= wanderTimer)
            {
                Vector3 newPos = RandomNavSphere(transform.position, wanderRadius, -1);
                agent.SetDestination(newPos);
                timer = 0f;
            }
            agent.isStopped = false;
        }

        // Feed agent's actual movement speed into the Animator Blend Tree ("Speed")
        if (animator != null)
        {
            float currentSpeed = agent.velocity.magnitude;
            animator.SetFloat("Speed", currentSpeed);
        }
    }

    // Helper method to find a random walkable point on the NavMesh
    private Vector3 RandomNavSphere(Vector3 origin, float dist, int layermask)
    {
        Vector3 randDirection = Random.insideUnitSphere * dist;
        randDirection += origin;
        NavMeshHit navHit;
        NavMesh.SamplePosition(randDirection, out navHit, dist, layermask);
        return navHit.position;
    }

    public void TakeDamage(float damageAmount, Vector3 hitPoint)
    {
        if (isDead) return;

        currentHealth -= damageAmount;
        Debug.Log($"{gameObject.name} took {damageAmount} damage! Current Health: {currentHealth}");

        if (currentHealth <= 0)
        {
            Die();
        }
        else
        {
            if (animator != null && !string.IsNullOrEmpty(hitAnimationTrigger))
            {
                animator.SetTrigger(hitAnimationTrigger);
            }
        }
    }

    private void Die()
    {
        isDead = true;
        if (agent != null) agent.isStopped = true;
        if (agent != null) agent.enabled = false;

        if (animator != null && !string.IsNullOrEmpty(deathAnimationTrigger))
        {
            animator.SetTrigger(deathAnimationTrigger);
        }

        Collider col = GetComponent<Collider>();
        if (col != null) col.enabled = false;

        Destroy(gameObject, 3f);
    }
}
