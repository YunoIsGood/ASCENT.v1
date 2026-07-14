using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using System.Collections;
using UnityEngine.Rendering; 
using UnityEngine.Rendering.Universal; 

public class AugmentUIManager : MonoBehaviour
{    
    public static AugmentUIManager instance;
    
    [Header("매니저 연결")]
    public OrbManager orbManager;
    public AugmentManager augmentManager;

    [Header("UI 구성요소")]
    public GameObject augmentPanel; 
    public Button[] optionButtons;  
    
    public Image[] iconImages;
    public TextMeshProUGUI[] nameTexts;
    public TextMeshProUGUI[] descriptionTexts;

    [Header("이펙트")]
    public GameObject augmentParticlePrefab;
    private GameObject currentParticleInstance; 

    [Header("전역 스탯 아이콘")]
    public Sprite damageIcon;
    public Sprite attackSpeedIcon;
    public Sprite healIcon;
    public Sprite maxHealthIcon;

    [Header("스탯 등급별 버튼 색상")]
    public Color lowColor = Color.gray;                                
    public Color mediumColor = new Color(0.3f, 0.8f, 0.3f);     
    public Color highColor = Color.yellow;                               

    [Header("시간 복구 및 포스트 프로세싱 설정")]
    [SerializeField] private float timeTransitionDuration = 0.4f; 
    [SerializeField] private Volume globalVolume;                
    [SerializeField] private float maxChromaticIntensity = 1.0f;  
    
    [SerializeField] private float maxLensDistortionIntensity = -0.3f; 

    private ChromaticAberration chromaticAberration;              
    private LensDistortion lensDistortion;                        
    private Coroutine timeScaleCoroutine; 

    void Awake()
    {
        instance = this;   

        if (globalVolume != null)
        {
            if (globalVolume.profile.TryGet<ChromaticAberration>(out var chromatic))
            {
                chromaticAberration = chromatic;
            }
            
            if (globalVolume.profile.TryGet<LensDistortion>(out var distortion))
            {
                lensDistortion = distortion;
            }
        }
    }

    private float GetLevelMultiplier(int level)
    {
        if (level == 2) return 4.0f;
        if (level >= 3) return 7.0f; 
        return 1f;
    }

    public void OpenAugmentUI()
    {
        SoundManager.instance.SetBGMBlur(true);
        
        if (timeScaleCoroutine != null) StopCoroutine(timeScaleCoroutine);
        Time.timeScale = 0f; 
        augmentPanel.SetActive(true);

        if (chromaticAberration != null) chromaticAberration.intensity.value = 0f;
        if (lensDistortion != null) lensDistortion.intensity.value = 0f; 

        if (augmentParticlePrefab != null && currentParticleInstance == null)
        {
            currentParticleInstance = Instantiate(augmentParticlePrefab, augmentPanel.transform);
            currentParticleInstance.transform.SetAsFirstSibling();
        }

        GenerateRandomOptions();
    }

    private void GenerateRandomOptions()
    {
        List<OrbData> availableOrbs = new List<OrbData>(orbManager.allOrbTypes);

        for (int i = 0; i < optionButtons.Length; i++)
        {
            optionButtons[i].onClick.RemoveAllListeners();

            int randomChance = Random.Range(0, 100);

            if (randomChance < 20) 
            {
                int statChoice = Random.Range(0, 4);
                if (statChoice == 0) SetupGlobalDamage(i);
                else if (statChoice == 1) SetupGlobalAttackSpeed(i);
                else if (statChoice == 2) SetupPlayerHeal(i);
                else SetupMaxHealthUp(i);
            }
            else 
            {
                if (availableOrbs.Count > 0)
                {
                    int randIndex = Random.Range(0, availableOrbs.Count);
                    OrbData selectedOrb = availableOrbs[randIndex];
                    availableOrbs.RemoveAt(randIndex); 

                    SetupOrbUpgrade(i, selectedOrb);
                }
                else
                {
                    SetupGlobalDamage(i); 
                }
            }
        }
    }

    private void SetupOrbUpgrade(int index, OrbData orb)
    {
        iconImages[index].sprite = orb.orbIcon;

        Image buttonBg = optionButtons[index].GetComponent<Image>();
        if (buttonBg != null) buttonBg.color = orb.orbColor;

        List<OrbController> currentOrbs = orbManager.GetOwnedOrbsOfData(orb);
        OrbController targetOrb = null;
        
        foreach (var o in currentOrbs)
        {
            if (o.currentLevel < 3)
            {
                targetOrb = o;
                break;
            }
        }

        if (currentOrbs.Count == 0)
        {
            nameTexts[index].text = $"{orb.orbName} #1";
            descriptionTexts[index].text = $"<color=green>새로운 구체 획득!</color>\n{orb.orbDescription}\n\n기본 피해량: {orb.baseDamage}";
        }
        else if (targetOrb == null)
        {
            int nextNumber = currentOrbs.Count + 1; 
            nameTexts[index].text = $"{orb.orbName} #{nextNumber}";
            descriptionTexts[index].text = $"<color=blue>추가 구체 획득!</color>\n{orb.orbDescription}\n\n기본 피해량: {orb.baseDamage}\n<size=80%>({orb.orbName} 구체가 최대 레벨입니다)</size>";
        }
        else
        {
            int targetIndex = currentOrbs.IndexOf(targetOrb) + 1;
            int currentLevel = targetOrb.currentLevel;

            nameTexts[index].text = $"{orb.orbName} #{targetIndex}";

            float currentDmg = orb.baseDamage * GetLevelMultiplier(currentLevel);
            float nextDmg = orb.baseDamage * GetLevelMultiplier(currentLevel + 1);

            if (currentLevel + 1 == 3)
            {
                descriptionTexts[index].text = $"{orb.orbDescription}\n\nLv.{currentLevel} -> <color=red>Lv.3 (MAX)</color>\n피해량: {currentDmg} -> <color=red>{nextDmg}</color>";
            }
            else
            {
                descriptionTexts[index].text = $"{orb.orbDescription}\n\nLv.{currentLevel} -> <color=green>Lv.{currentLevel + 1}</color>\n피해량: {currentDmg} -> <color=yellow>{nextDmg}</color>";
            }
        }

        optionButtons[index].onClick.AddListener(() => {
            CloseUI();
            augmentManager.SelectOrbAugment(orb);
        });
    }

    private void SetupGlobalDamage(int index)
    {
        float randomDmg = Mathf.Round(Random.Range(0.05f, 0.35f) * 100f) / 100f;

        iconImages[index].sprite = damageIcon;
        nameTexts[index].text = "근력 강화";
        descriptionTexts[index].text = $"모든 구체의 데미지가 <color=white>{randomDmg * 100}%</color> 증가합니다.";

        Image buttonBg = optionButtons[index].GetComponent<Image>();
        if (buttonBg != null) buttonBg.color = GetStatColor(randomDmg, 0.15f, 0.25f);

        optionButtons[index].onClick.AddListener(() => {
            CloseUI();
            orbManager.UpgradeGlobalDamage(randomDmg);
        });
    }

    private void SetupGlobalAttackSpeed(int index)
    {
        float randomSpeed = Mathf.Round(Random.Range(0.05f, 0.35f) * 100f) / 100f;

        iconImages[index].sprite = attackSpeedIcon;
        nameTexts[index].text = "신속";
        descriptionTexts[index].text = $"모든 구체의 공격 속도가 <color=white>{randomSpeed * 100}%</color> 증가합니다.";

        Image buttonBg = optionButtons[index].GetComponent<Image>();
        if (buttonBg != null) buttonBg.color = GetStatColor(randomSpeed, 0.15f, 0.25f);

        optionButtons[index].onClick.AddListener(() => {
            CloseUI();
            orbManager.UpgradeGlobalAttackSpeed(randomSpeed);
        });
    }

    private void SetupPlayerHeal(int index)
    {
        float randomHeal = Mathf.Round(Random.Range(25f, 55f));

        iconImages[index].sprite = healIcon;
        nameTexts[index].text = "응급 처치";
        descriptionTexts[index].text = $"플레이어의 체력을 즉시 <color=green>{randomHeal}</color>만큼 회복합니다.";

        Image buttonBg = optionButtons[index].GetComponent<Image>();
        if (buttonBg != null) buttonBg.color = GetStatColor(randomHeal, 25f, 35f);

        optionButtons[index].onClick.AddListener(() => {
            CloseUI();
            if (PlayerManager.Instance != null)
            {
                PlayerManager.Instance.Heal(randomHeal);
            }
        });
    }

    private void SetupMaxHealthUp(int index)
    {
        float randomMaxHp = Mathf.Round(Random.Range(10f, 30f));

        iconImages[index].sprite = maxHealthIcon;
        nameTexts[index].text = "생명력 확장";
        descriptionTexts[index].text = $"최대 체력이 영구히 <color=yellow>+{randomMaxHp}</color> 증가합니다.";

        Image buttonBg = optionButtons[index].GetComponent<Image>();
        if (buttonBg != null) buttonBg.color = GetStatColor(randomMaxHp, 15f, 25f);

        optionButtons[index].onClick.AddListener(() => {
            CloseUI();
            if (PlayerManager.Instance != null)
            {
                PlayerManager.Instance.IncreaseMaxHealth(randomMaxHp);
            }
        });
    }

    private Color GetStatColor(float value, float lowCut, float highCut)
    {
        if (value < lowCut) 
            return lowColor;       
        else if (value < highCut) 
            return mediumColor;    
        else 
            return highColor;      
    }

    private void CloseUI()
    {
        SoundManager.instance.PlaySFX("Choose");
        SoundManager.instance.SetBGMBlur(false);

        if (currentParticleInstance != null)
        {
            Destroy(currentParticleInstance);
            currentParticleInstance = null; 
        }

        augmentPanel.SetActive(false);

        if (timeScaleCoroutine != null) StopCoroutine(timeScaleCoroutine);
        timeScaleCoroutine = StartCoroutine(AnimateTimeScale(Time.timeScale, 1f));
    }

    private IEnumerator AnimateTimeScale(float startValue, float targetValue)
    {
        float time = 0f;
        float defaultFixedDeltaTime = 0.02f; 

        while (time < timeTransitionDuration)
        {
            time += Time.unscaledDeltaTime; 
            float t = time / timeTransitionDuration;
            
            float timeT = Mathf.SmoothStep(0f, 1f, t); 
            float currentScale = Mathf.Lerp(startValue, targetValue, timeT);
            
            Time.timeScale = currentScale;
            Time.fixedDeltaTime = defaultFixedDeltaTime * currentScale; 
            float effectT = Mathf.Pow(1f - t, 3f); 

            if (chromaticAberration != null)
            {
                chromaticAberration.intensity.value = effectT * maxChromaticIntensity;
            }

            if (lensDistortion != null)
            {
                lensDistortion.intensity.value = effectT * maxLensDistortionIntensity;
            }

            yield return null;
        }

        Time.timeScale = targetValue;
        Time.fixedDeltaTime = defaultFixedDeltaTime;

        if (chromaticAberration != null) chromaticAberration.intensity.value = 0f;
        if (lensDistortion != null) lensDistortion.intensity.value = 0f; 
    }
}