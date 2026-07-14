using UnityEngine;
using TMPro; 

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("게임 상태")]
    public bool isShopActive = false; 

    [Header("재화 관리")]
    [SerializeField] private int currentGold = 0; 
    public TextMeshProUGUI goldText; 

    public int CurrentGold => currentGold;

    void Awake()
    {
        if (Instance == null) { Instance = this; }
        else { Destroy(gameObject); }
    }

    void Start()
    {
        UpdateGoldUI();
    }

    public void AddGold(int amount)
    {
        currentGold += amount;
        UpdateGoldUI();
        Debug.Log($"골드 획득! 현재 골드: {currentGold}");
    }

    public bool UseGold(int amount)
    {
        if (currentGold >= amount)
        {
            currentGold -= amount;
            UpdateGoldUI();
            return true;
        }
        
        Debug.LogWarning("골드가 부족합니다!");
        return false;
    }

    private void UpdateGoldUI()
    {
        if (goldText != null)
        {
            goldText.text = $"{currentGold}G";
        }
    }
}