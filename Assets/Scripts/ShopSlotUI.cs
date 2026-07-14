using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using DG.Tweening; // DOTween 사용

public class ShopSlotUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public Image itemIcon;
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI priceText;
    public Button buyButton;

    private ShopItemData currentItem;
    private Vector3 originalScale;

    void Awake()
    {
        originalScale = transform.localScale;
    }

    public void Setup(ShopItemData itemData)
    {
        currentItem = itemData;
        itemIcon.sprite = itemData.itemIcon;
        nameText.text = itemData.itemName;
        priceText.text = $"{itemData.price} G";

        nameText.color = GetGradeColor(itemData.itemGrade);

        buyButton.onClick.RemoveAllListeners();
        buyButton.onClick.AddListener(OnBuyClicked);
    }

    private void OnBuyClicked()
    {
        if (currentItem != null)
        {
            ShopUIManager.Instance.BuyItem(this, currentItem);
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        transform.DOScale(originalScale * 1.05f, 0.2f).SetEase(Ease.OutQuad).SetUpdate(true);
        
        if (currentItem != null)
        {
            string gradeColor = "#FFFFFF"; // 기본 화이트
            switch (currentItem.itemGrade)
            {
                case ItemGrade.Normal: gradeColor = "#A0A0A0"; break; 
                case ItemGrade.Rare: gradeColor = "#32CD32"; break;   
                case ItemGrade.Epic: gradeColor = "#FF00FF"; break;   
                case ItemGrade.Legendary: gradeColor = "#FFD700"; break; 
            }

            string tooltipContent = $"<b>{currentItem.itemName}</b>\n<color={gradeColor}>[{currentItem.itemGrade}]</color>\n\n{currentItem.description}";
            
            ShopUIManager.Instance.ShowTooltip(tooltipContent, transform.position);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        transform.DOScale(originalScale, 0.2f).SetEase(Ease.OutQuad).SetUpdate(true);
        
        ShopUIManager.Instance.HideTooltip();
    }

    private Color GetGradeColor(ItemGrade grade)
    {
        return grade switch
        {
            ItemGrade.Normal => Color.white,
            ItemGrade.Rare => new Color(0.2f, 0.6f, 1f),
            ItemGrade.Epic => new Color(0.8f, 0.2f, 1f), 
            ItemGrade.Legendary => new Color(1f, 0.8f, 0f), 
            _ => Color.white
        };
    }
}