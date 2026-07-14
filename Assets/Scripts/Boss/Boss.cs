using UnityEngine;
using UnityEngine.UI; 
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using TMPro; 
using UnityEngine.SceneManagement; 

public class Boss : MonoBehaviour
{
    public Animator anim;

    [Header("보스 이동 설정")]
    [SerializeField] private Transform playerTransform; 
    [SerializeField] private float smoothTime = 0.3f;    
    [SerializeField] private float yOffset = 4f;        
    private float yVelocity = 0f;                               

    [Header("보스 체력 및 UI")]
    [SerializeField] private float maxHealth = 500f;    
    private float currentHealth; 
    [SerializeField] private Image healthBarFill;      
    [SerializeField] private TextMeshProUGUI healthText; 

    [Header("페이즈 진입 조건 (비율)")]
    [SerializeField] private float phase2HealthRatio = 0.7f;
    [SerializeField] private float phase3HealthRatio = 0.3f;

    [Header("연출 설정")]
    [SerializeField] private GameObject hitEffectImage; 
    [SerializeField] private float hitEffectDuration = 0.1f; 
    public BattleIntro battleIntro;

    [Header("공격 설정")]
    [SerializeField] private float attackCoolTime = 3f; 
    public GameObject damageTextPrefab;                 

    [Header("상태 관리")]
    private bool isCombatStarted = false;             
    private int currentPhase = 1; 
    private bool isInvincible = false; 
    private bool isDead = false; 
    
    private bool isTransitioning = false; 
    
    private Coroutine attackLoopCoroutine; 
    private Coroutine phaseTransitionCoroutine; 

    [Header("페이즈별 공격 패턴")]
    public BossAttackBase[] phase1RandomAttacks; 
    public BossAttackBase[] phase2RandomAttacks; 
    public BossAttackBase[] phase3RandomAttacks; 

    private List<GameObject> activeProjectiles = new List<GameObject>();

    void Start()
    {
        SoundManager.instance.PlayBGM("Space");
        StartCoroutine(StartLaugh());
        if (anim != null) anim.SetTrigger("Intro"); 
        currentHealth = maxHealth;
        UpdateHealthBar(); 
        if (hitEffectImage != null) hitEffectImage.SetActive(false);
        if (anim == null) anim = GetComponent<Animator>(); 
    }

    IEnumerator StartLaugh()
    {
        yield return new WaitForSeconds(1f);
        SoundManager.instance.PlaySFX("Laugh");
    }

    public void StartCombat()
    {
        if (isCombatStarted || isDead) return; 
        isCombatStarted = true;
        currentPhase = 1; 

        attackLoopCoroutine = StartCoroutine(AttackLoopRoutine()); 
        Debug.Log("보스전 1페이즈 시작!");
    }

    public void ResumeCombat()
    {
        if (isDead) return;
        
        isInvincible = false;
        
        if (attackLoopCoroutine != null) StopCoroutine(attackLoopCoroutine);
        attackLoopCoroutine = StartCoroutine(AttackLoopRoutine());
        
        Debug.Log($"{currentPhase}페이즈 공격 재개!");
    }

    void Update()
    {
        if (isDead) return; 
        if (GameManager.Instance != null && GameManager.Instance.isShopActive) return;

        if (playerTransform != null)
        {
            float targetY = playerTransform.position.y + yOffset;
            float newY = Mathf.SmoothDamp(transform.position.y, targetY, ref yVelocity, smoothTime);
            transform.position = new Vector3(transform.position.x, newY, transform.position.z);
        }
    }

    public void TakeDamage(float damage)
    {
        if (isDead || !isCombatStarted || isInvincible || isTransitioning) return;

        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0f, maxHealth);
        UpdateHealthBar(); 
        PlayHitEffect();

        if (damageTextPrefab != null)
        {
            GameObject textObj = Instantiate(damageTextPrefab, transform.position, Quaternion.identity);
            if (textObj.TryGetComponent(out MonoBehaviour damageTextScript)) 
            {
                textObj.GetComponent<DamageText>().Setup(damage);
            }
        }

        if (currentHealth <= 0f)
        {
            Die();
            return; 
        }

        if (currentHealth <= maxHealth * phase3HealthRatio && currentPhase == 2)
        {
            phaseTransitionCoroutine = StartCoroutine(PhaseTransitionRoutine(3));
        }
        else if (currentHealth <= maxHealth * phase2HealthRatio && currentPhase == 1)
        {
            phaseTransitionCoroutine = StartCoroutine(PhaseTransitionRoutine(2));
        }
    }

    IEnumerator PhaseTransitionRoutine(int nextPhase)
    {
        if (isDead || isTransitioning) yield break;

        isTransitioning = true; 
        isInvincible = true;    
        currentPhase = nextPhase;
        
        if (attackLoopCoroutine != null) StopCoroutine(attackLoopCoroutine);

        ClearProjectiles();
        
        Glitch glitch = FindAnyObjectByType<Glitch>();
        if (glitch != null) glitch.isCutscenePaused = true;

        Debug.Log($"{nextPhase}페이즈 전환 중...");

        float targetX = 0f;
        
        if (nextPhase == 2) 
        {
            targetX = -10f; 
            anim.SetTrigger("Attack4");
            SoundManager.instance.PlaySFX("Roar");
        }
        else if (nextPhase == 3) 
        {
            targetX = 5f; 
            anim.SetTrigger("Attack5");
            SoundManager.instance.PlaySFX("Roar");
        }
        
        transform.DOMoveX(targetX, 5f).SetEase(Ease.InOutQuad);

        yield return new WaitForSeconds(1f); 
        
        if (battleIntro != null)
        {
            battleIntro.PlayBattleIntro(nextPhase); 
            yield return new WaitForSeconds(3f); 
        }
        else
        {
            yield return new WaitForSeconds(3f);
        }

        if (glitch != null) glitch.isCutscenePaused = false;
        
        isTransitioning = false; 
        ResumeCombat();
    }

    private void ClearProjectiles()
    {
        foreach (var proj in activeProjectiles)
        {
            if (proj != null) Destroy(proj);
        }
        activeProjectiles.Clear();
    }

    IEnumerator AttackLoopRoutine()
    {
        yield return new WaitForSeconds(attackCoolTime);
        while (true)
        {
            if (GameManager.Instance != null && GameManager.Instance.isShopActive)
            {
                yield return new WaitUntil(() => !GameManager.Instance.isShopActive);
            }

            BossAttackBase[] currentAttacks = currentPhase switch {
                1 => phase1RandomAttacks,
                2 => phase2RandomAttacks,
                3 => phase3RandomAttacks,
                _ => null
            };

            if (currentAttacks != null && currentAttacks.Length > 0)
            {
                int randomIndex = Random.Range(0, currentAttacks.Length);
                yield return StartCoroutine(currentAttacks[randomIndex].ExecuteAttack());
            }
            
            yield return new WaitForSeconds(attackCoolTime);
        }
    }

    public void RegisterProjectile(GameObject proj) { if (proj != null) activeProjectiles.Add(proj); }
    
    private void PlayHitEffect() 
    { 
        if (hitEffectImage != null) 
        { 
            CancelInvoke(nameof(ResetHitEffect)); 
            hitEffectImage.SetActive(true); 
            Invoke(nameof(ResetHitEffect), hitEffectDuration); 
        } 
    }
    
    private void ResetHitEffect() 
    { 
        if (hitEffectImage != null) hitEffectImage.SetActive(false); 
    }
    
    void UpdateHealthBar() 
    { 
        if (healthBarFill != null) 
        {
            healthBarFill.fillAmount = currentHealth / maxHealth; 
        }

        if (healthText != null)
        {
            healthText.text = $"{(int)currentHealth} / {(int)maxHealth}";
        }
    }

    void Die() 
    { 
        if (isDead) return; 
        isDead = true;           
        isInvincible = true;       
        isTransitioning = false;   
        
        Debug.Log("보스 처치!"); 
        
        if (attackLoopCoroutine != null) StopCoroutine(attackLoopCoroutine);
        if (phaseTransitionCoroutine != null) StopCoroutine(phaseTransitionCoroutine);
        
        Glitch glitch = FindAnyObjectByType<Glitch>();
        if (glitch != null) glitch.isCutscenePaused = false;
        
        ClearProjectiles(); 
        
        if (anim != null) anim.SetTrigger("Death"); 
        
        StartCoroutine(DeathRoutine()); 
    }

    IEnumerator DeathRoutine()
    {
        yield return new WaitForSeconds(3f);
        
        if (GameManager.Instance != null)
        {
            GameManager.Instance.isShopActive = true;
        }
        
        if (Loading.Instance != null)
        {
            Loading.Instance.CloseAndLoadScene("Ending");
        }
        else
        {
            SceneManager.LoadScene("Ending");
        }
    }
}