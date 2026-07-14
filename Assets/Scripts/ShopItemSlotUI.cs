using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class ShopItemSlotUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public Image itemIconImage;
    private string itemName;
    private string itemDescription;
    private ItemGrade itemGrade;

    void Start()
    {
        RectTransform rect = GetComponent<RectTransform>();
    }

    public void Setup(ShopItemData data)
    {
        itemIconImage.sprite = data.itemIcon;
        itemName = data.itemName;
        itemDescription = data.description;
        itemGrade = data.itemGrade;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {

        if (TooltipUI.Instance == null)
        {
            Debug.LogError("TooltipUI 매니저를 찾을 수 없습니다!"); 
        }
        else
        {
            string gradeColor = "#FFFFFF";
            switch (itemGrade)
            {
                case ItemGrade.Normal: gradeColor = "#A0A0A0"; break; // 깔끔한 은회색
                case ItemGrade.Rare: gradeColor = "#32CD32"; break;   // 라임그린
                case ItemGrade.Epic: gradeColor = "#FF00FF"; break;   // 마젠타
                case ItemGrade.Legendary: gradeColor = "#FFD700"; break; // 고급스러운 황금색
            }

            string fullTitle = $"{itemName}\n<color={gradeColor}>[{itemGrade}]</color>";
            
            TooltipUI.Instance.ShowTooltip(fullTitle, itemDescription, transform.position);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (TooltipUI.Instance != null)
        {
            TooltipUI.Instance.gameObject.SetActive(false);
        }
    }
}