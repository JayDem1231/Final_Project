using TMPro;
using UnityEngine.UI;
using UnityEngine;

public class PlayerHealthBarUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Slider healthSlider;
    [SerializeField] private Image fillImage;
    [SerializeField] private TextMeshProUGUI hpText;

    [Header("Color Shift")]
    [SerializeField] private bool useColorShift = true;
    [SerializeField] private Color fullHealthColor = new Color(0.2f, 0.85f, 0.35f); // Green
    [SerializeField] private Color midHealthColor = new Color(0.95f, 0.75f, 0.15f);  // Yellow
    [SerializeField] private Color lowHealthColor = new Color(0.9f, 0.18f, 0.18f);  // Red
    [SerializeField] private float colorSmoothSpeed = 8f;

    private Color targetColor;

    private void Awake()
    {
        targetColor = fullHealthColor;
        if (fillImage != null && useColorShift)
            fillImage.color = fullHealthColor;
    }

    private void Update()
    {
        if (useColorShift && fillImage != null)
        {
            fillImage.color = Color.Lerp(fillImage.color, targetColor, Time.deltaTime * colorSmoothSpeed);
        }
    }

    public void UpdateHealth(float currentHealth, float maxHealth)
    {
        float clampedMax = Mathf.Max(1f, maxHealth);
        float clampedCurrent = Mathf.Clamp(currentHealth, 0f, clampedMax);
        float ratio = clampedCurrent / clampedMax;

        if (healthSlider != null)
        {
            healthSlider.minValue = 0f;
            healthSlider.maxValue = 1f;
            healthSlider.value = ratio;
        }
        else if (fillImage != null)
        {
            fillImage.fillAmount = ratio;
        }

        if (hpText != null)
        {
            hpText.text = $"{Mathf.CeilToInt(clampedCurrent)} / {Mathf.CeilToInt(clampedMax)}";
        }

        if (!useColorShift) return;

        if (ratio > 0.5f)
        {
            float t = (ratio - 0.5f) / 0.5f;
            targetColor = Color.Lerp(midHealthColor, fullHealthColor, t);
        }
        else
        {
            float t = ratio / 0.5f;
            targetColor = Color.Lerp(lowHealthColor, midHealthColor, t);
        }
    }
}
