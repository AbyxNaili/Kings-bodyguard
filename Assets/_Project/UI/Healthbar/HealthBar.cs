using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    [Header("UI References")]
    public Image foreground;
    public Image ghostBar;

    [Header("Settings")]
    public float lerpSpeed = 0.05f; // How fast the ghost bar catches up

    private float targetFillAmount = 1f;
    private float ghostDelayTimer;
    private float maxHealth;
    private Health healthScript;

    void Awake()
    {
        healthScript = transform.parent.GetComponentInChildren<Health>();

        if (healthScript == null)
        {
            Debug.LogError("HealthBar could not find Health script on siblings!");
        }
    }

    void OnEnable()
    {
        if (healthScript != null)
        {
            healthScript.HealthChanged += HandleHealthChanged;

            maxHealth = healthScript.MaxHealth;
        }
    }

    void OnDisable()
    {
        if (healthScript != null)
        {
            healthScript.HealthChanged -= HandleHealthChanged;
        }
    }

    private void HandleHealthChanged(int currentHealth)
    {
        targetFillAmount = currentHealth / maxHealth;
        foreground.fillAmount = targetFillAmount;
    }

    public void UpdateHealth(float currentHealth, float maxHealth)
    {
        targetFillAmount = currentHealth / maxHealth;

        foreground.fillAmount = targetFillAmount;
    }

    void Update()
    {
        if (ghostBar.fillAmount > (targetFillAmount + 0.02f))
        {
            ghostDelayTimer += Time.deltaTime;

            if (ghostDelayTimer > 0.5f) // 0.5s timer
            {
                ghostBar.fillAmount = Mathf.Lerp(ghostBar.fillAmount, targetFillAmount, lerpSpeed);
            }
        }
        else
        {
            ghostDelayTimer = 0;
            ghostBar.fillAmount = targetFillAmount;
        }
    }
}
