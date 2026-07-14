using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class SettingUIManager : MonoBehaviour
{
    [Header("UI 패널 연결")]
    public CanvasGroup fadeOverlay; 
    public RectTransform mainMenuPanel; 
    public RectTransform settingsPanel; 
    
    [Header("버튼 연결")]
    public Button btnResume;        
    public Button btnOpenSettings;  
    public Button btnCloseSettings; 
    public Button btnQuit;          

    [Header("애니메이션 설정")]
    public float duration = 0.4f;       
    public float mainHiddenX = -1200f;  
    public float settingsHiddenX = 1200f; 
    
    public float mainShownX = 0f;       
    public float settingsShownX = 400f; 
    public float bgOpacity = 0.7f;      

    private bool isPaused = false;
    private bool isSettingsOpen = false;

    void Start()
    {
        btnResume.onClick.AddListener(ResumeGame);
        btnOpenSettings.onClick.AddListener(OpenSettings);
        btnCloseSettings.onClick.AddListener(CloseSettings);

        btnResume.onClick.AddListener(PlayClickSound);
        btnOpenSettings.onClick.AddListener(PlayClickSound);
        btnCloseSettings.onClick.AddListener(PlayClickSound);
        btnQuit.onClick.AddListener(PlayClickSound);

        InitUI();
    }

    void InitUI()
    {
        fadeOverlay.alpha = 0f;
        fadeOverlay.gameObject.SetActive(false);
        
        mainMenuPanel.anchoredPosition = new Vector2(mainHiddenX, mainMenuPanel.anchoredPosition.y);
        settingsPanel.anchoredPosition = new Vector2(settingsHiddenX, settingsPanel.anchoredPosition.y);

        
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isSettingsOpen)
            {
                CloseSettings(); 
            }
            else
            {
                TogglePauseMenu(); 
            }
        }
    }

    public void TogglePauseMenu()
    {
        isPaused = !isPaused;

        if (isPaused)
        {
            Time.timeScale = 0f;
            fadeOverlay.gameObject.SetActive(true);
            
            fadeOverlay.DOFade(bgOpacity, duration).SetUpdate(true);
            mainMenuPanel.DOAnchorPosX(mainShownX, duration).SetUpdate(true).SetEase(Ease.OutCubic);

        }
        else
        {
            CloseSettings();
            Time.timeScale = 1f;
            
            fadeOverlay.DOFade(0f, duration).SetUpdate(true);
            mainMenuPanel.DOAnchorPosX(mainHiddenX, duration).SetUpdate(true).SetEase(Ease.InCubic)
                .OnComplete(() => {
                    fadeOverlay.gameObject.SetActive(false);
                    
                    if (GameManager.Instance != null && GameManager.Instance.isShopActive)
                    {
                        return; 
                    }

                });
        }
    }

    private void OpenSettings()
    {
        if (isSettingsOpen) return;
        isSettingsOpen = true;
        settingsPanel.DOAnchorPosX(settingsShownX, duration).SetUpdate(true).SetEase(Ease.OutCubic);
    }

    private void CloseSettings()
    {
        if (!isSettingsOpen) return;
        isSettingsOpen = false;
        settingsPanel.DOAnchorPosX(settingsHiddenX, duration).SetUpdate(true).SetEase(Ease.InCubic);
    }

    private void ResumeGame() => TogglePauseMenu();

    private void PlayClickSound()
    {
        if (SoundManager.instance != null) SoundManager.instance.PlaySFX("Click");
    }
}