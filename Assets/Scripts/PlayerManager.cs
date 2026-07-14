using UnityEngine;
using UnityEngine.UI; 
using System.Collections;
using TMPro;

public class PlayerManager : MonoBehaviour
{
    public static PlayerManager Instance;
    
    [Header("UI 연결")]
    public Image healthBarFill; 
    public TMP_Text healthText;

    [Header("컴포넌트 연결")]
    public HitEffectManager hitEffectManager;
    public SpriteRenderer spriteRenderer;
    
    [Header("스탯")]
    public float maxHealth = 100f;
    [SerializeField] public float currentHealth;
    
    public bool isDamageable => !isHitInvincible && !isComboInvincible;

    private bool isHitInvincible = false;   
    private bool isComboInvincible = false;

    private bool isDead = false; 
    private Coroutine colorCoroutine; 
    
    private Color originalColor;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        Time.timeScale = 1;
        if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();
        
        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
        }
        else
        {
            originalColor = Color.white; 
        }

        currentHealth = maxHealth;
        UpdateHealthBar();
    }

    private void ResetInvincibilityState()
    {
        if (colorCoroutine != null) StopCoroutine(colorCoroutine);
        
        isHitInvincible = false;
        isComboInvincible = false;
        
        if (spriteRenderer != null) spriteRenderer.color = originalColor;
    }

    public void TakeDamage(float damage)
    {
        if (isDead) return; 
        if (!isDamageable || GameManager.Instance.isShopActive) return;

        if (currentHealth - damage <= 0f)
        {
            currentHealth = 0f;
            UpdateHealthBar();
            Die(); 
            return; 
        }

        SoundManager.instance.PlaySFX("Hit");
        hitEffectManager.PlayPlayerHitEffect(); 
        currentHealth -= damage;
        UpdateHealthBar();

        ResetInvincibilityState();
        colorCoroutine = StartCoroutine(NoDamageTime());
    }

    public void TakeLavaDamage(float damage)
    {
        if (isDead) return; 
        if (GameManager.Instance.isShopActive) return;

        if (currentHealth - damage <= 0f)
        {
            currentHealth = 0f;
            UpdateHealthBar();
            Die(); 
            return; 
        }

        currentHealth -= damage;
        UpdateHealthBar();
    }

    public void Heal(float amount)
    {
        if (isDead) return;
        currentHealth += amount;
        currentHealth = Mathf.Clamp(currentHealth, 0f, maxHealth);
        UpdateHealthBar();
    }

    public void IncreaseMaxHealth(float amount)
    {
        maxHealth += amount;
        currentHealth += amount; 
        UpdateHealthBar();
    }

    void UpdateHealthBar()
    {
        if (healthBarFill != null) healthBarFill.fillAmount = currentHealth / maxHealth;

        if (healthText != null)
        {
            int currentInt = Mathf.RoundToInt(currentHealth);
            int maxInt = Mathf.RoundToInt(maxHealth);
            healthText.text = $"{currentInt} / {maxInt}";
        }
    }

    IEnumerator NoDamageTime()
    {
        isHitInvincible = true;

        float duration = 2f; 
        float elapsedTime = 0f;
        float colorChangeSpeed = 1f; 

        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            float hue = (elapsedTime * colorChangeSpeed) % 1f; 
            spriteRenderer.color = Color.HSVToRGB(hue, 1f, 1f);
            yield return null;
        }

        spriteRenderer.color = originalColor;
        isHitInvincible = false;
        colorCoroutine = null;
    }

    public void StartComboRainbowMode(float duration)
    {
        if (isDead) return;
        
        ResetInvincibilityState();
        colorCoroutine = StartCoroutine(ComboRainbowTime(duration));
    }

    public void StopComboRainbowMode()
    {
        if (isComboInvincible)
        {
            ResetInvincibilityState();
            colorCoroutine = null;
        }
    }

    IEnumerator ComboRainbowTime(float duration)
    {
        isComboInvincible = true;
        float colorChangeSpeed = 2f;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float hue = (Time.time * colorChangeSpeed) % 1f; 
            spriteRenderer.color = Color.HSVToRGB(hue, 0.8f, 1f); 
            yield return null;
        }

        spriteRenderer.color = originalColor;
        isComboInvincible = false;
        colorCoroutine = null;
    }

    private void Die()
    {
        isDead = true; 
        
        ResetInvincibilityState();
        
        Debug.Log("플레이어 사망!");
        Loading.Instance.PlayerDieClose(); 
    }
}