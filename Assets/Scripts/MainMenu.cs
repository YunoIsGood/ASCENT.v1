using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;           // Slider, Button, Image 등 UI 컴포넌트 사용
using UnityEngine.Audio;        // AudioMixer 사용
using UnityEngine.EventSystems; // 마우스 호버 이벤트 사용
using DG.Tweening;              // DOTween 애니메이션 사용
using System.Collections.Generic;

public class MainMenu : MonoBehaviour
{
    [Header("설정창 UI (DOTween)")]
    public RectTransform settingsPanel;
    public Button btnOpenSettings;
    public float panelDuration = 0.4f;
    public float settingsHiddenX = 1200f;
    public float settingsShownX = 400f;
    private bool isSettingsOpen = false;

    [Header("버튼 호버 효과 (Fill Amount)")]
    public float hoverDuration = 0.2f;
    
    public List<Button> menuButtons = new List<Button>(); 
    public List<Image> hoverImages = new List<Image>(); 

    [Header("볼륨 설정 (AudioMixer & Sliders)")]
    public AudioMixer audioMixer;
    public Slider masterSlider;
    public Slider bgmSlider;
    public Slider sfxSlider;

    private void Start()
    {
        Time.timeScale = 1;
        SoundManager.instance.PlayBGM("MenuBGM");
        if (settingsPanel != null)
        {
            settingsPanel.anchoredPosition = new Vector2(settingsHiddenX, settingsPanel.anchoredPosition.y);
        }

        InitHoverEffects();

        if (btnOpenSettings != null)
        {
            btnOpenSettings.onClick.AddListener(ToggleSettings);
        }

        if (masterSlider != null) masterSlider.onValueChanged.AddListener(SetMasterVolume);
        if (bgmSlider != null) bgmSlider.onValueChanged.AddListener(SetBGMVolume);
        if (sfxSlider != null) sfxSlider.onValueChanged.AddListener(SetSFXVolume);
    }

    private void InitHoverEffects()
    {
        foreach (var img in hoverImages)
        {
            if (img != null)
                img.fillAmount = 0f;
        }

        for (int i = 0; i < menuButtons.Count; i++)
        {
            int index = i; 
            if (menuButtons[index] == null) continue;

            EventTrigger trigger = menuButtons[index].gameObject.AddComponent<EventTrigger>();

            EventTrigger.Entry entryEnter = new EventTrigger.Entry { eventID = EventTriggerType.PointerEnter };
            entryEnter.callback.AddListener((data) => OnHoverEnter(index));
            trigger.triggers.Add(entryEnter);

            EventTrigger.Entry entryExit = new EventTrigger.Entry { eventID = EventTriggerType.PointerExit };
            entryExit.callback.AddListener((data) => OnHoverExit(index));
            trigger.triggers.Add(entryExit);
        }
    }

    public void PlayButton() { SoundManager.instance.PlaySFX("Click"); SceneManager.LoadScene("Tutorial"); }
    public void ExitButton() { Application.Quit(); }

    public void ToggleSettings()
    {
        isSettingsOpen = !isSettingsOpen;
        if (isSettingsOpen) OpenSettings();
        else CloseSettings();
    }

    public void OpenSettings()
    {
        SoundManager.instance.PlaySFX("Click");
        settingsPanel.DOAnchorPosX(settingsShownX, panelDuration).SetUpdate(true).SetEase(Ease.OutCubic);
    }

    public void CloseSettings()
    {
        SoundManager.instance.PlaySFX("Click");
        settingsPanel.DOAnchorPosX(settingsHiddenX, panelDuration).SetUpdate(true).SetEase(Ease.InCubic);
    }

    private void OnHoverEnter(int index)
    {
        if (index >= 0 && index < hoverImages.Count && hoverImages[index] != null)
        {
            hoverImages[index].DOFillAmount(1f, hoverDuration).SetUpdate(true).SetEase(Ease.OutCubic);
        }
    }

    private void OnHoverExit(int index)
    {
        if (index >= 0 && index < hoverImages.Count && hoverImages[index] != null)
        {
            hoverImages[index].DOFillAmount(0f, hoverDuration).SetUpdate(true).SetEase(Ease.InCubic);
        }
    }

    public void SetMasterVolume(float volume) { if (audioMixer != null) audioMixer.SetFloat("MasterVol", Mathf.Log10(Mathf.Clamp(volume, 0.0001f, 1f)) * 20f); }
    public void SetBGMVolume(float volume) { if (audioMixer != null) audioMixer.SetFloat("BGMVol", Mathf.Log10(Mathf.Clamp(volume, 0.0001f, 1f)) * 20f); }
    public void SetSFXVolume(float volume) { if (audioMixer != null) audioMixer.SetFloat("SFXVol", Mathf.Log10(Mathf.Clamp(volume, 0.0001f, 1f)) * 20f); }
}