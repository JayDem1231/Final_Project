using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private PlayerHealthBarUI healthBarUI;
    [SerializeField] private GameOverManager gameOverManager;
    [SerializeField] private ComboController comboControllerToDisableOnDeath;
    [SerializeField] private float invulnerabilityDuration = 0.4f;

    public float CurrentHealth { get; private set; }
    public float MaxHealth => maxHealth;

    private float invulnTimer = 0f;
    private bool isDead = false;

    private void Awake()
    {
        CurrentHealth = maxHealth;
        if (healthBarUI != null)
            healthBarUI.UpdateHealth(CurrentHealth, maxHealth);
    }

    private void Update()
    {
        if (invulnTimer > 0f)
            invulnTimer -= Time.deltaTime;
    }

    public void TakeDamage(float amount)
    {
        if (isDead || amount <= 0f || invulnTimer > 0f) return;

        CurrentHealth = Mathf.Max(0f, CurrentHealth - amount);
        invulnTimer = invulnerabilityDuration;

        if (healthBarUI != null)
            healthBarUI.UpdateHealth(CurrentHealth, maxHealth);

        if (CurrentHealth <= 0f)
        {
            Die();
        }
    }

    public void Heal(float amount)
    {
        if (isDead || amount <= 0f) return;

        CurrentHealth = Mathf.Min(maxHealth, CurrentHealth + amount);

        if (healthBarUI != null)
            healthBarUI.UpdateHealth(CurrentHealth, maxHealth);
    }

    private void Die()
    {
        if (isDead) return;
        isDead = true;

        if (comboControllerToDisableOnDeath != null)
            comboControllerToDisableOnDeath.enabled = false;

        if (gameOverManager != null)
            gameOverManager.ShowGameOver();
    }
}
