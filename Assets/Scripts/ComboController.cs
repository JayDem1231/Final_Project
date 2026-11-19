using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(CharacterController))]
public class ComboController : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private float rotationSpeed = 15f;
    [SerializeField] private float gravity = -9.81f;
    [SerializeField] private float jumpHeight = 1.5f;
    [SerializeField] private LayerMask groundMask;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.2f;

    [Header("Combat References")]
    [SerializeField] private Animator animator;
    [SerializeField] private WeaponHitbox weaponHitbox;
    [SerializeField] private string[] attackAnimationNames = { "Attack1", "Attack2", "Attack3" };

    private CharacterController controller;
    private Vector3 velocity;
    private bool isGrounded;

    // Combo state tracking
    private int comboStep = 0;
    private bool attackRequested = false;
    private bool isAttacking = false;
    private float lastAttackTime;

    public Camera mainCamera;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    private void Update()
    {
        // 1. Handle Ground check & Gravity
        isGrounded = Physics.CheckSphere(groundCheck.position, groundCheckRadius, groundMask);
        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f; // Small downward force to keep grounded tightly
        }

        // 2. Handle Combat Input & Logic
        HandleCombatInput();
        CheckComboReset();

        // 3. Handle Movement & Jump (Lock movement if locked during attack if desired)
        HandleMovement();
    }

    private void HandleMovement()
    {
        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");

        Vector3 cameraForward = mainCamera.transform.forward;
        Vector3 cameraRight = mainCamera.transform.right;

        cameraForward.Normalize();
        cameraRight.Normalize();

        Vector3 moveDir = (moveX * cameraRight + moveZ * cameraForward).normalized;

        if (moveDir.magnitude >= 0.1f)
        {
            // Rotate player towards movement direction smoothly
            float targetAngle = Mathf.Atan2(moveDir.x, moveDir.z) * Mathf.Rad2Deg;
            float angle = Mathf.LerpAngle(transform.eulerAngles.y, targetAngle, rotationSpeed * Time.deltaTime);
            transform.rotation = Quaternion.Euler(0f, angle, 0f);

            // Move character (prevent movement if attacking optionally, or let them move)
            if (!isAttacking)
            {
                controller.Move(moveDir * moveSpeed * Time.deltaTime);
            }
        }

        // Jump input
        if (Input.GetButtonDown("Jump") && isGrounded && !isAttacking)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        // Apply gravity velocity
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);

        // Update animator movement parameters if you have a blend tree
        if (animator != null)
        {
            animator.SetFloat("Speed", moveDir.magnitude);
        }
    }

    private void HandleCombatInput()
    {
        // Trigger attack using the E key
        if (Input.GetKeyDown(KeyCode.E))
        {
            if (!isAttacking)
            {
                StartAttackSequence();
            }
            else
            {
                // Buffer the next attack if mid-combo
                attackRequested = true;
            }
        }
    }

    private void StartAttackSequence()
    {
        isAttacking = true;
        comboStep = 0;
        ExecuteAttack();
    }

    private void ExecuteAttack()
    {
        attackRequested = false;
        lastAttackTime = Time.time;

        if (comboStep < attackAnimationNames.Length)
        {
            animator.SetTrigger(attackAnimationNames[comboStep]);
        }
    }

    // --- Animation Event Hooks ---

    public void AnimationEvent_EnableHitbox()
    {
        if (weaponHitbox != null) weaponHitbox.EnableHitbox();
    }

    public void AnimationEvent_DisableHitbox()
    {
        if (weaponHitbox != null) weaponHitbox.DisableHitbox();
    }

    public void AnimationEvent_AttackFinished()
    {
        if (attackRequested && comboStep < attackAnimationNames.Length - 1)
        {
            comboStep++;
            ExecuteAttack();
        }
        else
        {
            ResetCombo();
        }
    }

    private void CheckComboReset()
    {
        if (isAttacking && Time.time - lastAttackTime > 1.5f)
        {
            ResetCombo();
        }
    }

    private void ResetCombo()
    {
        isAttacking = false;
        attackRequested = false;
        comboStep = 0;
        if (weaponHitbox != null) weaponHitbox.DisableHitbox();
    }

    // Visualize ground check sphere in editor
    private void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }
}
