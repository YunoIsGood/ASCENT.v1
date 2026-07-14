using UnityEngine;
using UnityEngine.UI;

public class VolumeSlider : MonoBehaviour
{
    public enum VolumeType { Master, BGM, SFX }
    
    [Header("설정")]
    public VolumeType volumeType;
    [SerializeField] private Slider slider;

    [Header("기본 시작 볼륨 (0.0 ~ 1.0)")]
    [Range(0f, 1f)] public float defaultVolume = 1.0f; 

    private void Awake()
    {
        if (slider == null) slider = GetComponent<Slider>();
    }

    private void Start()
    {
        slider.value = defaultVolume;

        UpdateVolume(defaultVolume);
        slider.onValueChanged.AddListener(UpdateVolume);
    }

    private void UpdateVolume(float value)
    {
        if (SoundManager.instance == null) return;

        switch (volumeType)
        {
            case VolumeType.Master:
                SoundManager.instance.SetMasterVolume(value);
                break;
            case VolumeType.BGM:
                SoundManager.instance.SetBGMVolume(value);
                break;
            case VolumeType.SFX:
                SoundManager.instance.SetSFXVolume(value);
                break;
        }
    }
}