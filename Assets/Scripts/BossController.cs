using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class BossController : MonoBehaviour, IDamageable
{
    [Header("Cutscene Entrance")]
    [SerializeField] private bool waitForCutscene = true;
    private bool isActivated = false;

    [Header("Stats")]
    [SerializeField] private float maxHealth = 500f;
    private float currentHealth;

    [Header("AI & Movement")]
    [SerializeField] private NavMeshAgent agent;
    [SerializeField] private Transform playerTransform;
    [SerializeField] private float aggroRange = 20f;
    [SerializeField] private float attackRange = 3.0f;
    [SerializeField] private float rotationSpeed = 8f;

    [Header("Combo Settings")]
    [Tooltip("Exact trigger names in your Boss Animator for each step of the combo.")]
    [SerializeField] private string[] comboTriggers = { "Combo1", "Combo2", "Combo3" };
    [Tooltip("Cooldown pause after a combo finishes so the player can punish.")]
    [SerializeField] private float comboRecoveryCooldown = 2.5f;
    [Tooltip("Extra forward step impulse applied when a swing starts.")]
    [SerializeField] private float swingLungeDistance = 1.2f;

    [Header("Weapon Hitbox")]
    [SerializeField] private Collider weaponHitbox;
    [SerializeField] private float baseAttackDamage = 15f;
    [SerializeField] private float finisherDamageMultiplier = 1.5f;

    [Header("Hit Flash")]
    [SerializeField] private Color hitFlashColor = Color.red;
    [SerializeField] private float flashDuration = 0.12f;
    private readonly List<Renderer> renderers = new List<Renderer>();
    private readonly List<Color[]> originalColors = new List<Color[]>();
    private Coroutine flashCoroutine;

    [Header("Animator Parameters")]
    [SerializeField] private Animator animator;
    [SerializeField] private string speedParam = "Speed";
    [SerializeField] private string deathTrigger = "Death";

    [Header("Boss Audio")]
    [SerializeField] private AudioSource bossAudioSource;
    [SerializeField] private AudioClip secondAttackSFX;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip soundClip;


    // State tracking
    private bool isDead = false;
    private bool isPerformingCombo = false;
    private bool canContinueCombo = false;
    private int currentComboIndex = 0;
    private int currentComboStep = 0;
    private float nextAllowedComboTime = 0f;

    private void Awake()
    {
        currentHealth = maxHealth;
        isActivated = !waitForCutscene;

        if (agent == null) agent = GetComponent<NavMeshAgent>();
        if (animator == null) animator = GetComponentInChildren<Animator>();

        if (waitForCutscene)
        {
            if (agent != null) agent.enabled = false;
            gameObject.SetActive(false); // Hidden in the sky/off-arena until cutscene starts
        }
        if (playerTransform == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null) playerTransform = player.transform;
        }

        if (weaponHitbox != null)
        {
            weaponHitbox.isTrigger = true;
            weaponHitbox.enabled = false;
        }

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
                if (mats[i].HasProperty("_BaseColor"))
                    colors[i] = mats[i].GetColor("_BaseColor");
                else if (mats[i].HasProperty("_Color"))
                    colors[i] = mats[i].color;
                else
                    colors[i] = Color.white;
            }
            originalColors.Add(colors);
        }
    }

    private void Update()
    {
        if (!isActivated || isDead || playerTransform == null || agent == null || !agent.enabled) return;
        //if (isDead || playerTransform == null || agent == null || !agent.enabled) return;

        float distanceToPlayer = Vector3.Distance(transform.position, playerTransform.position);

        if (isPerformingCombo)
        {
            // Keep tracking the player slightly during combo wind-ups
            FacePlayer(rotationSpeed * 0.6f);
        }
        else if (distanceToPlayer <= attackRange)
        {
            agent.isStopped = true;
            FacePlayer(rotationSpeed);

            if (Time.time >= nextAllowedComboTime && comboTriggers.Length > 0)
            {
                StartCombo();
            }
        }
        else if (distanceToPlayer <= aggroRange)
        {
            agent.isStopped = false;
            agent.SetDestination(playerTransform.position);
        }
        else
        {
            agent.isStopped = true;
        }

        if (animator != null && !string.IsNullOrEmpty(speedParam))
        {
            float currentSpeed = agent.isStopped ? 0f : agent.velocity.magnitude;
            animator.SetFloat(speedParam, currentSpeed);
        }
    }

    private void StartCombo()
    {
        isPerformingCombo = true;
        canContinueCombo = false;
        currentComboIndex = 0;
        agent.isStopped = true;

        TriggerComboStep(currentComboIndex);
    }

    private void TriggerComboStep(int index)
    {
        if (animator == null || index >= comboTriggers.Length) return;

        FacePlayer(rotationSpeed * 2f);
        animator.SetTrigger(comboTriggers[index]);

        // Small forward step so the boss closes distance between swings
        if (swingLungeDistance > 0f && agent.isOnNavMesh)
        {
            agent.Move(transform.forward * swingLungeDistance);
        }
    }

    // =========================================================================
    // ANIMATION EVENTS (Call these from your Boss attack animation clips!)
    // =========================================================================

    /// <summary>
    /// Place on the active swing frame to turn on the boss weapon hitbox.
    /// </summary>
    public void EnableHitbox()
    {
        if (isDead || weaponHitbox == null) return;
        weaponHitbox.enabled = true;

        if (weaponHitbox != null)
            weaponHitbox.enabled = true;

        //if (currentComboStep == 2 && bossAudioSource != null && secondAttackSFX != null)
        //{
            //bossAudioSource.PlayOneShot(secondAttackSFX);
        //}
    }

    /// <summary>
    /// Place when the swing follow-through finishes to turn off the hitbox.
    /// </summary>
    public void DisableHitbox()
    {
        if (weaponHitbox != null)
        {
            weaponHitbox.enabled = false;
        }
    }

    /// <summary>
    /// Place near the end of Combo1 and Combo2 clips.
    /// If the player is still close, the boss chains into the next hit; otherwise it stops early.
    /// </summary>
    public void CheckComboChain()
    {
        if (isDead) return;

        DisableHitbox();
        currentComboIndex++;

        bool hasMoreSteps = currentComboIndex < comboTriggers.Length;
        float distanceToPlayer = Vector3.Distance(transform.position, playerTransform.position);
        bool playerStillInRange = distanceToPlayer <= (attackRange + 1.5f);

        //
        if (currentComboStep == 2 && bossAudioSource != null && secondAttackSFX != null)
        {
            bossAudioSource.PlayOneShot(secondAttackSFX);
        }
        //
        if (hasMoreSteps && playerStillInRange)
        {
            TriggerComboStep(currentComboIndex);
        }
        else
        {
            EndCombo();
        }
    }

    /// <summary>
    /// Place at the very end of the final combo animation (or call as a fallback).
    /// </summary>
    public void EndCombo()
    {
        DisableHitbox();
        isPerformingCombo = false;
        currentComboIndex = 0;
        nextAllowedComboTime = Time.time + comboRecoveryCooldown;
    }

    // =========================================================================
    // COMBAT & DAMAGE
    // =========================================================================

    private void OnTriggerEnter(Collider other)
    {
        if (isDead || weaponHitbox == null || !weaponHitbox.enabled) return;
        if (!other.CompareTag("Player")) return;

        IDamageable playerDamageable = other.GetComponentInParent<IDamageable>();
        if (playerDamageable != null)
        {
            bool isFinisher = (currentComboIndex == comboTriggers.Length - 1);
            float finalDamage = isFinisher ? baseAttackDamage * finisherDamageMultiplier : baseAttackDamage;

            playerDamageable.TakeDamage(finalDamage, transform.position);

            // Prevent hitting the player multiple times in the same single swing
            DisableHitbox();
        }
    }

    public void TakeDamage(float damageAmount, Vector3 hitPoint)
    {
        if (isDead) return;

        currentHealth -= damageAmount;
        TriggerHitFlash();

        // Notice: Unlike regular enemies, the boss does NOT play a flinch animation on every hit
        // so the player can't stunlock it out of its combo!
        if (currentHealth <= 0f)
        {
            Die();
        }
    }

    private void FacePlayer(float speed)
    {
        Vector3 direction = playerTransform.position - transform.position;
        direction.y = 0f;
        if (direction.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * speed);
        }
    }

    private void TriggerHitFlash()
    {
        if (flashCoroutine != null) StopCoroutine(flashCoroutine);
        flashCoroutine = StartCoroutine(HitFlashRoutine());
    }

    private IEnumerator HitFlashRoutine()
    {
        SetRenderersColor(hitFlashColor);
        yield return new WaitForSeconds(flashDuration);
        RestoreOriginalColors();
        flashCoroutine = null;
    }

    private void SetRenderersColor(Color color)
    {
        for (int i = 0; i < renderers.Count; i++)
        {
            if (renderers[i] == null) continue;
            Material[] mats = renderers[i].materials;
            for (int j = 0; j < mats.Length; j++)
            {
                if (mats[j].HasProperty("_BaseColor")) mats[j].SetColor("_BaseColor", color);
                else if (mats[j].HasProperty("_Color")) mats[j].color = color;
            }
        }
    }

    private void RestoreOriginalColors()
    {
        for (int i = 0; i < renderers.Count; i++)
        {
            if (renderers[i] == null) continue;
            Material[] mats = renderers[i].materials;
            for (int j = 0; j < mats.Length && j < originalColors[i].Length; j++)
            {
                if (mats[j].HasProperty("_BaseColor")) mats[j].SetColor("_BaseColor", originalColors[i][j]);
                else if (mats[j].HasProperty("_Color")) mats[j].color = originalColors[i][j];
            }
        }
    }

    private void Die()
    {
        if (isDead) return;
        isDead = true;
        isPerformingCombo = false;
        DisableHitbox();

        if (QuestManager.Instance != null)
        {
            QuestManager.Instance.AdvanceQuest(); // Advances from "Defeat the boss" -> next quest!
        }

        if (flashCoroutine != null) StopCoroutine(flashCoroutine);
        RestoreOriginalColors();

        if (agent != null)
        {
            agent.isStopped = true;
            agent.enabled = false;
        }

        if (animator != null && !string.IsNullOrEmpty(deathTrigger))
        {
            animator.SetTrigger(deathTrigger);
            audioSource.PlayOneShot(soundClip);
        }

        Collider col = GetComponent<Collider>();
        if (col != null) col.enabled = false;

        Destroy(gameObject, 4f);
    }

    public void ActivateBossAfterCutscene()
    {
        isActivated = true;
        if (agent != null)
        {
            agent.enabled = true;
            agent.isStopped = false;
        }
    }
}
