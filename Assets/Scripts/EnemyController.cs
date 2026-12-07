using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Audio;

public class EnemyController : MonoBehaviour, IDamageable
{
    [Header("Stats")]
    [SerializeField] private float maxHealth = 100f;
    private float currentHealth;

    [Header("AI & Movement")]
    [SerializeField] private NavMeshAgent agent;
    [SerializeField] private Transform playerTransform;
    [SerializeField] private float chaseRange = 10f;
    [SerializeField] private float attackRange = 2.2f;
    [SerializeField] private float attackCooldown = 1.5f;
    private float lastAttackTime = -999f;

    [Header("Wandering Settings")]
    [SerializeField] private float wanderRadius = 7f;
    [SerializeField] private float wanderTimer = 4f;
    private float timer;

    [Header("Hit Flash")]
    [SerializeField] private Color hitFlashColor = Color.red;
    [SerializeField] private float flashDuration = 0.12f;
    private readonly List<Renderer> renderers = new List<Renderer>();
    private readonly List<Color[]> originalColors = new List<Color[]>();
    private Coroutine flashCoroutine;

    [Header("References & Animations")]
    [SerializeField] private Animator animator;
    [SerializeField] private string attackAnimationTrigger = "Attack";
    [SerializeField] private string hitAnimationTrigger = "Hit";
    [SerializeField] private string deathAnimationTrigger = "Death";

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip soundClip;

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

        timer = wanderTimer;
        CacheRenderers();
    }

    private void CacheRenderers()
    {
        renderers.Clear();
        originalColors.Clear();

        GetComponentsInChildren(true, renderers);
        foreach (Renderer rend in renderers)
        {
            Material[] mats = rend.materials;
            Color[] colors = new Color[mats.Length];
            for (int i = 0; i < mats.Length; i++)
            {
                colors[i] = mats[i].HasProperty("_Color") ? mats[i].color : Color.white;
            }
            originalColors.Add(colors);
        }
    }

    private void Update()
    {
        if (isDead || playerTransform == null || agent == null || !agent.enabled) return;

        float distanceToPlayer = Vector3.Distance(transform.position, playerTransform.position);

        if (distanceToPlayer <= attackRange)
        {
            // --- ATTACK STATE ---
            agent.isStopped = true;
            FacePlayer();

            if (Time.time >= lastAttackTime + attackCooldown)
            {
                lastAttackTime = Time.time;
                if (animator != null && !string.IsNullOrEmpty(attackAnimationTrigger))
                {
                    animator.SetTrigger(attackAnimationTrigger);
                    audioSource.PlayOneShot(soundClip);
                }
            }
        }
        else if (distanceToPlayer <= chaseRange)
        {
            // --- CHASE STATE ---
            agent.isStopped = false;
            agent.SetDestination(playerTransform.position);
        }
        else
        {
            // --- WANDER STATE ---
            agent.isStopped = false;
            timer += Time.deltaTime;
            if (timer >= wanderTimer)
            {
                Vector3 newPos = RandomNavSphere(transform.position, wanderRadius, -1);
                agent.SetDestination(newPos);
                timer = 0f;
            }
        }

        if (animator != null)
        {
            float currentSpeed = agent.isStopped ? 0f : agent.velocity.magnitude;
            animator.SetFloat("Speed", currentSpeed);
        }
    }

    private void FacePlayer()
    {
        Vector3 direction = playerTransform.position - transform.position;
        direction.y = 0f;
        if (direction.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 10f);
        }
    }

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
        TriggerHitFlash();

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

    private void TriggerHitFlash()
    {
        if (flashCoroutine != null)
        {
            StopCoroutine(flashCoroutine);
        }
        flashCoroutine = StartCoroutine(HitFlashRoutine());
    }

    private IEnumerator HitFlashRoutine()
    {
        for (int i = 0; i < renderers.Count; i++)
        {
            if (renderers[i] == null) continue;
            Material[] mats = renderers[i].materials;
            for (int j = 0; j < mats.Length; j++)
            {
                if (mats[j].HasProperty("_Color"))
                {
                    mats[j].color = hitFlashColor;
                }
            }
        }

        yield return new WaitForSeconds(flashDuration);

        RestoreOriginalColors();
        flashCoroutine = null;
    }

    private void RestoreOriginalColors()
    {
        for (int i = 0; i < renderers.Count; i++)
        {
            if (renderers[i] == null) continue;
            Material[] mats = renderers[i].materials;
            for (int j = 0; j < mats.Length && j < originalColors[i].Length; j++)
            {
                if (mats[j].HasProperty("_Color"))
                {
                    mats[j].color = originalColors[i][j];
                }
            }
        }
    }

    private void Die()
    {
        isDead = true;
        if (flashCoroutine != null) StopCoroutine(flashCoroutine);
        RestoreOriginalColors();

        if (agent != null)
        {
            agent.isStopped = true;
            agent.enabled = false;
        }

        if (animator != null && !string.IsNullOrEmpty(deathAnimationTrigger))
        {
            animator.SetTrigger(deathAnimationTrigger);
        }

        Collider col = GetComponent<Collider>();
        if (col != null) col.enabled = false;

        Destroy(gameObject, 3f);
    }
}
