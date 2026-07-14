using UnityEngine;
using DG.Tweening; 

public class CatIntro : MonoBehaviour
{
    [Header("UI 요소 연결")]
    public RectTransform blackPanel; // 검은색 창
    public RectTransform catImage;   // 고양이 이미지

    private Vector2 panelTargetPos;
    private Vector2 catTargetPos;

    void Start()
    {   
        
        panelTargetPos = blackPanel.anchoredPosition;
        catTargetPos = catImage.anchoredPosition;

        blackPanel.anchoredPosition = new Vector2(1500f, panelTargetPos.y);
        catImage.anchoredPosition = new Vector2(1500f, catTargetPos.y);

        ShowUI();
    }

    public void ShowUI()
    {
        Sequence seq = DOTween.Sequence();

        seq.Append(blackPanel.DOAnchorPos(panelTargetPos, 0.5f).SetEase(Ease.OutCubic));

        seq.Append(catImage.DOAnchorPos(catTargetPos, 0.5f).SetEase(Ease.OutCubic));
        
    }
}