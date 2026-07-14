using UnityEngine;
using UnityEngine.UI; 

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance; 

    [Header("--- Level & Exp Settings ---")]
    public int currentLevel = 1;
    public float currentExp = 0f;
    public float maxExp = 100f;              // 레벨업에 필요한 기본 경험치
    public float expGrowthMultiplier = 1.2f; // 레벨업 시 다음 요구 경험치 증가율

    [Header("--- UI Elements ---")]
    public Slider expSlider; 

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        UpdateExpUI();
    }

    public void AddExp(float amount)
    {
        currentExp += amount;

        while (currentExp >= maxExp)
        {
            LevelUp();
        }

        UpdateExpUI();
    }

    private void LevelUp()
    {
        currentExp -= maxExp; 
        currentLevel++;
        maxExp = Mathf.Round(maxExp * expGrowthMultiplier); 
        SoundManager.instance.PlaySFX("LevelUp");

        if (AugmentUIManager.instance != null)
        {
            AugmentUIManager.instance.OpenAugmentUI();
        }
    }

    public void UpdateExpUI()
    {
        if (expSlider != null)
        {
            expSlider.maxValue = maxExp;
            expSlider.value = currentExp;
        }
    }
}