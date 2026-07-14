using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TooltipUI : MonoBehaviour
{
    public static TooltipUI Instance;

    [Header("텍스트 UI 컴포넌트 연결")]
    public TMP_Text titleText;       
    public TMP_Text descriptionText; 

    [Header("위치 오프셋 설정")]
    public Vector2 positionOffset = new Vector2(0f, -60f);

    private RectTransform rectTransform;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        rectTransform = GetComponent<RectTransform>();
        
        gameObject.SetActive(false);
    }

    public void ShowTooltip(string title, string desc, Vector3 slotPosition)
    {
        gameObject.SetActive(true);
        
        if (titleText != null) titleText.text = title;
        if (descriptionText != null) descriptionText.text = desc;

        transform.SetAsLastSibling();

        rectTransform.position = slotPosition;
        
        Vector3 localPos = rectTransform.localPosition;
        localPos.x += positionOffset.x; 
        localPos.y += positionOffset.y; 
        localPos.z = 0f;               
        rectTransform.localPosition = localPos;

        
    }

    public void HideTooltip()
    {
        gameObject.SetActive(false);
    }
}