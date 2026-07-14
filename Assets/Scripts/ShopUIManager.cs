using UnityEngine;
using UnityEngine.UI; 
using System.Collections.Generic;
using System.Collections;
using TMPro;
using DG.Tweening; 

public class ShopUIManager : MonoBehaviour
{
    public static ShopUIManager Instance;

    [Header("UI 요소")]
    public GameObject shopPanel;       
    public ShopSlotUI[] shopSlots;     

    [Header("데이터베이스")]
    public List<ShopItemData> allItems; 

    [Header("툴팁 UI")]
    public GameObject tooltipPanel;
    public TextMeshProUGUI tooltipText;

    [Header("플레이어 연결")]
    public Transform playerItemContainer;

    [Header("우측 인벤토리 UI")]
    public GameObject inventoryPanel; 
    public Transform uiItemContainer; 
    public GameObject uiItemPrefab;   

    [Header("🌟 고양이 엔피시 연출 UI (CatIntro)")]
    public RectTransform blackPanel; 
    public RectTransform catImage;   
    private Vector2 panelTargetPos;  
    private Vector2 catTargetPos;    
    
    [Header("🌟 애니메이션 속도")]
    public float tweenDuration = 0.3f; 

    [Header("🌟 고양이 대사 UI")]
    public TextMeshProUGUI tutorialText;
    public float typingSpeed = 0.05f;
    public GameObject imageFrame1;   
    public GameObject imageFrame2;   
    public float animationSpeed = 0.15f;
    
    [Header("🌟 고양이 옆 골드 표시 UI")]
    public TextMeshProUGUI goldDisplayText; 

    [Header("🌟 외부 보유 아이템 UI (다른 캔버스)")]
    public GameObject externalInventoryCanvas; 
    public Button openInventoryButton;         
    public Button closeInventoryButton;         

    [SerializeField] private List<string> randomWelcomeTexts = new List<string>() 
    {
        "어떤 물건이 필요하신가요?",
        "플레이어님에게 딱 맞는 물건으로 준비했습니다.",
        "어서오세요.",
        "환율이 많이 올랐네요."
    };

    [SerializeField] private List<string> randomNoGoldTexts = new List<string>();

    private bool isTyping = false;
    private ShopArea currentShop; 
    private Sequence currentTweenSeq;

    void Awake()
    {
        Instance = this;
        shopPanel.SetActive(false);
        tooltipPanel.SetActive(false);
        
        CloseExternalInventory(); 

        if (openInventoryButton != null) openInventoryButton.onClick.AddListener(OpenExternalInventory);
        if (closeInventoryButton != null) closeInventoryButton.onClick.AddListener(CloseExternalInventory);

        panelTargetPos = blackPanel.anchoredPosition;
        catTargetPos = catImage.anchoredPosition;
        
        if (goldDisplayText != null && goldDisplayText.transform.parent != catImage)
        {
            goldDisplayText.transform.SetParent(catImage, false);
        }
    }

    public void OpenShop(ShopArea shop)
    {
        if (SoundManager.instance != null) SoundManager.instance.SetBGMBlur(true);
        CloseExternalInventory();

        if (shopPanel.activeSelf)
        {
            CloseShop();
            DOVirtual.DelayedCall(tweenDuration * 2f, () => OpenShop(shop)).SetUpdate(true);
            return;
        }

        currentShop = shop;
        shopPanel.SetActive(true);

        if (inventoryPanel != null) inventoryPanel.SetActive(false);

        for (int i = 0; i < shopSlots.Length && i < currentShop.myItems.Length; i++)
        {
            if (currentShop.myItems[i] != null)
            {
                shopSlots[i].gameObject.SetActive(true);
                shopSlots[i].Setup(currentShop.myItems[i]); 
            }
            else
            {
                shopSlots[i].gameObject.SetActive(false);
            }
        }
        
        currentTweenSeq?.Kill();
        
        blackPanel.anchoredPosition = new Vector2(1500f, panelTargetPos.y);
        catImage.anchoredPosition = new Vector2(1500f, catTargetPos.y);

        currentTweenSeq = DOTween.Sequence().SetUpdate(true);
        currentTweenSeq.Append(blackPanel.DOAnchorPos(panelTargetPos, tweenDuration).SetEase(Ease.OutCubic));
        currentTweenSeq.Append(catImage.DOAnchorPos(catTargetPos, tweenDuration).SetEase(Ease.OutCubic));
        
        currentTweenSeq.OnComplete(() => {
            string randomMsg = randomWelcomeTexts[Random.Range(0, randomWelcomeTexts.Count)];
            PlayText(randomMsg);
        });

        if (goldDisplayText != null && GameManager.Instance != null)
        {
            goldDisplayText.text = $"현재 골드:{GameManager.Instance.CurrentGold}";
        }

        if (GameManager.Instance != null) GameManager.Instance.isShopActive = true;

        Time.timeScale = 0f; 
    }

    public void CloseShop()
    {
        if (SoundManager.instance != null) SoundManager.instance.SetBGMBlur(false);
        if (!shopPanel.activeSelf) return;

        HideTooltip();
        StopAllCoroutines();
        isTyping = false;
        
        CloseExternalInventory(); 
        
        tutorialText.text = "";
        imageFrame1.SetActive(true);
        imageFrame2.SetActive(false);

        currentTweenSeq?.Kill();
        currentTweenSeq = DOTween.Sequence().SetUpdate(true);
        
        currentTweenSeq.Append(catImage.DOAnchorPos(new Vector2(1500f, catTargetPos.y), tweenDuration).SetEase(Ease.InCubic));
        currentTweenSeq.Append(blackPanel.DOAnchorPos(new Vector2(1500f, panelTargetPos.y), tweenDuration).SetEase(Ease.InCubic));
        
        currentTweenSeq.OnComplete(() => 
        {
            shopPanel.SetActive(false);
            
            CloseExternalInventory(); 

            Time.timeScale = 1f; 
            currentShop = null; 
            
            if (GameManager.Instance != null)
                GameManager.Instance.isShopActive = false;
        });
    }

    public void OpenExternalInventory()
    {
        if (externalInventoryCanvas != null) externalInventoryCanvas.SetActive(true);
        if (inventoryPanel != null) inventoryPanel.SetActive(true);
    }

    public void CloseExternalInventory()
    {
        if (externalInventoryCanvas != null) externalInventoryCanvas.SetActive(false);
        if (inventoryPanel != null) inventoryPanel.SetActive(false); 
    }

    #region 대사 및 애니메이션 제어
    public void PlayText(string message)
    {
        StopAllCoroutines(); 
        StartCoroutine(TypeSentence(message));
        StartCoroutine(AnimateCharacter());
    }

    IEnumerator TypeSentence(string message)
    {
        isTyping = true;
        tutorialText.text = ""; 

        foreach (char letter in message.ToCharArray())
        {
            tutorialText.text += letter;
            if (letter != ' ' && SoundManager.instance != null) SoundManager.instance.PlaySFX("text");
            yield return new WaitForSecondsRealtime(typingSpeed);
        }
        isTyping = false;
    }

    IEnumerator AnimateCharacter()
    {
        while (isTyping)
        {
            imageFrame1.SetActive(false);
            imageFrame2.SetActive(true);
            yield return new WaitForSecondsRealtime(animationSpeed);
            if (!isTyping) break;
            imageFrame1.SetActive(true);
            imageFrame2.SetActive(false);
            yield return new WaitForSecondsRealtime(animationSpeed);
        }
        imageFrame1.SetActive(true);
        imageFrame2.SetActive(false);
    }
    #endregion

    public ShopItemData GetRandomItemByWeight()
    {
        int totalWeight = 0;
        foreach (var item in allItems) totalWeight += item.weight;
        int randomValue = Random.Range(0, totalWeight);
        int cumulativeWeight = 0;
        foreach (var item in allItems)
        {
            cumulativeWeight += item.weight;
            if (randomValue < cumulativeWeight) return item;
        }
        return allItems[0]; 
    }

    public void BuyItem(ShopSlotUI slot, ShopItemData itemData)
    {
        if (GameManager.Instance.UseGold(itemData.price))
        {
            if (itemData.itemPrefab != null) Instantiate(itemData.itemPrefab, playerItemContainer);

            if (uiItemContainer != null && uiItemPrefab != null)
            {
                GameObject uiObj = Instantiate(uiItemPrefab, uiItemContainer);
                ShopItemSlotUI slotUI = uiObj.GetComponent<ShopItemSlotUI>();
                if (slotUI != null) slotUI.Setup(itemData);
            }

            if (currentShop != null)
            {
                for (int i = 0; i < shopSlots.Length; i++)
                {
                    if (shopSlots[i] == slot)
                    {
                        currentShop.myItems[i] = null;
                        break;
                    }
                }
            }

            slot.gameObject.SetActive(false); 
            HideTooltip();
            PlayText("감사합니다");
            
            if (goldDisplayText != null && GameManager.Instance != null)
            {
                goldDisplayText.text = $"현재 골드:{GameManager.Instance.CurrentGold}";
            }
        }
        else
        {
            if (randomNoGoldTexts != null && randomNoGoldTexts.Count > 0)
            {
                string randomRejectMsg = randomNoGoldTexts[Random.Range(0, randomNoGoldTexts.Count)];
                PlayText(randomRejectMsg);
            }
        }
    }

    public void ShowTooltip(string description, Vector3 slotPosition)
    {
        tooltipPanel.SetActive(true);
        tooltipText.text = description;
        tooltipPanel.transform.position = slotPosition + new Vector3(7.3f, 0, 0); 
    }

    public void HideTooltip() => tooltipPanel.SetActive(false);
}