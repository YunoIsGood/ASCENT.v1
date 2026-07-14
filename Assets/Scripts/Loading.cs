using System.Collections;
using UnityEngine;
using DG.Tweening;
using UnityEngine.SceneManagement;

public class Loading : MonoBehaviour
{
    public static Loading Instance;

    [Header("UI 요소")]
    [SerializeField] private RectTransform topBar;      
    [SerializeField] private RectTransform bottomBar;   

    [Header("로딩창 설정")]
    [SerializeField] private float openDuration = 1.0f;  
    [SerializeField] private float closeDuration = 0.8f; 

    [Header("외부 연출 참조")]
    [SerializeField] private BattleIntro battleIntro; 

    [Header("사망 패널 설정")]
    public GameObject diePanel;
    [SerializeField] private CanvasGroup diePanelCanvasGroup;

    [Header("사망 패널 애니메이션 요소 (에디터 연결 필수!)")]
    [SerializeField] private RectTransform leftImage;     // 왼쪽에서 나올 이미지
    [SerializeField] private RectTransform rightImage;    // 오른쪽에서 나올 이미지
    [SerializeField] private RectTransform deathText;     // 위에서 떨어질 텍스트
    [SerializeField] private RectTransform restartButton; // 위에서 떨어질 버튼 1
    [SerializeField] private RectTransform exitButton;    // 위에서 떨어질 버튼 2

    private Vector2 topBarClosedPos;
    private Vector2 bottomBarClosedPos;
    private float moveAmount;

    private Vector2 leftImgOriginPos;
    private Vector2 rightImgOriginPos;
    private Vector2 textOriginPos;
    private Vector2 restartBtnOriginPos;
    private Vector2 exitBtnOriginPos;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
        
        topBar.gameObject.SetActive(true);
        bottomBar.gameObject.SetActive(true);
        
        topBarClosedPos = topBar.anchoredPosition;
        bottomBarClosedPos = bottomBar.anchoredPosition;

        if (leftImage != null) leftImgOriginPos = leftImage.anchoredPosition;
        if (rightImage != null) rightImgOriginPos = rightImage.anchoredPosition;
        if (deathText != null) textOriginPos = deathText.anchoredPosition;
        if (restartButton != null) restartBtnOriginPos = restartButton.anchoredPosition;
        if (exitButton != null) exitBtnOriginPos = exitButton.anchoredPosition;
    }

    void Start()
    {
        moveAmount = topBar.rect.height;
        StartCoroutine(OpenSequenceRoutine());
    }

    private IEnumerator OpenSequenceRoutine()
    {
        yield return new WaitForSecondsRealtime(0.5f);
        
        topBar.DOAnchorPosY(topBarClosedPos.y + moveAmount, openDuration).SetEase(Ease.OutCubic).SetUpdate(true);
        bottomBar.DOAnchorPosY(bottomBarClosedPos.y - moveAmount, openDuration).SetEase(Ease.OutCubic).SetUpdate(true);

        yield return new WaitForSecondsRealtime(openDuration);

        if (battleIntro != null) battleIntro.StartBossBattle();
    }

    public void CloseAndLoadScene(string nextSceneName)
    {
        StartCoroutine(CloseSequenceRoutine(nextSceneName));
    }

    private IEnumerator CloseSequenceRoutine(string nextSceneName)
    {
        topBar.DOAnchorPosY(topBarClosedPos.y, closeDuration).SetEase(Ease.InCubic).SetUpdate(true);
        bottomBar.DOAnchorPosY(bottomBarClosedPos.y, closeDuration).SetEase(Ease.InCubic).SetUpdate(true);

        yield return new WaitForSecondsRealtime(closeDuration);

        yield return new WaitForSecondsRealtime(0.1f);
        if (!string.IsNullOrEmpty(nextSceneName))
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene(nextSceneName);
        }
    }


    public void PlayerDieClose()
    {
        StartCoroutine(PlayerDieSequenceRoutine());
    }

    private IEnumerator PlayerDieSequenceRoutine()
    {
        Time.timeScale = 0f; 

        topBar.DOAnchorPosY(topBarClosedPos.y, closeDuration).SetEase(Ease.InCubic).SetUpdate(true);
        bottomBar.DOAnchorPosY(bottomBarClosedPos.y, closeDuration).SetEase(Ease.InCubic).SetUpdate(true);

        yield return new WaitForSecondsRealtime(closeDuration);

        if (diePanel != null && diePanelCanvasGroup != null)
        {
            diePanelCanvasGroup.alpha = 0f;
            
            if (leftImage != null) leftImage.anchoredPosition = new Vector2(-1500f, leftImgOriginPos.y);
            if (rightImage != null) rightImage.anchoredPosition = new Vector2(1500f, rightImgOriginPos.y);
            if (deathText != null) deathText.anchoredPosition = new Vector2(textOriginPos.x, 1500f);
            if (restartButton != null) restartButton.anchoredPosition = new Vector2(restartBtnOriginPos.x, 1500f);
            if (exitButton != null) exitButton.anchoredPosition = new Vector2(exitBtnOriginPos.x, 1500f);

            diePanel.SetActive(true);

            Sequence seq = DOTween.Sequence();
            seq.SetUpdate(true);

            seq.Append(diePanelCanvasGroup.DOFade(1f, 0.3f));

            seq.Append(leftImage.DOAnchorPosX(leftImgOriginPos.x, 0.4f).SetEase(Ease.OutBack));
            seq.Join(rightImage.DOAnchorPosX(rightImgOriginPos.x, 0.4f).SetEase(Ease.OutBack));

            seq.Append(deathText.DOAnchorPosY(textOriginPos.y, 0.3f).SetEase(Ease.OutBack));
            seq.AppendInterval(0.05f); // 0.05초 대기
            seq.Append(restartButton.DOAnchorPosY(restartBtnOriginPos.y, 0.3f).SetEase(Ease.OutBack));
            seq.AppendInterval(0.05f);
            seq.Append(exitButton.DOAnchorPosY(exitBtnOriginPos.y, 0.3f).SetEase(Ease.OutBack));
        }
    }

    public void DiePanelRestart()
    {
        string currentSceneName = SceneManager.GetActiveScene().name;
        StartCoroutine(DiePanelLoadSceneRoutine(currentSceneName));
    }

    public void DiePanelExit(string menuSceneName)
    {
        StartCoroutine(DiePanelLoadSceneRoutine(menuSceneName));
    }

    private IEnumerator DiePanelLoadSceneRoutine(string sceneName)
    {
        if (diePanel != null) diePanel.SetActive(false);

        Time.timeScale = 1f; 
        yield return new WaitForSecondsRealtime(0.2f);

        SceneManager.LoadScene(sceneName);
    }
}