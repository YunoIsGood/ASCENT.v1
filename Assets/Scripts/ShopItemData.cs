using UnityEngine;

public enum ItemGrade { Normal, Rare, Epic, Legendary }

[CreateAssetMenu(fileName = "New Shop Item", menuName = "Game/Shop Item")]
public class ShopItemData : ScriptableObject
{
    public string itemName;
    [TextArea]
    public string description;
    public int price;
    public Sprite itemIcon;
    public GameObject itemPrefab; 

    [Header("상점 등장 확률 및 설정")]
    public ItemGrade itemGrade = ItemGrade.Normal;
    [Tooltip("숫자가 높을수록 상점에 자주 등장합니다.")]
    public int weight = 100; 
}