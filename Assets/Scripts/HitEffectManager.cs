using UnityEngine;
using System.Collections;
using DG.Tweening;
using UnityEngine.Rendering; 
using UnityEngine.Rendering.Universal; 

public class HitEffectManager : MonoBehaviour
{
    [Header("연결할 오브젝트")]
    [SerializeField] private GameObject darkOverlay;      

    [Header("연출 세부 설정")]
    [SerializeField] private float effectDuration = 0.2f;   
    [SerializeField] private float timeScaleAmount = 0.05f; 
    [SerializeField] private float restoreDuration = 0.3f;   
    [SerializeField] private float pitchDropDuration = 0.06f; 

    [Header("포스트 프로세싱 설정 (추가)")]
    [SerializeField] private Volume globalVolume;                
    [SerializeField] private float maxChromaticIntensity = 1.5f;  
    [SerializeField] private float maxLensDistortionIntensity = -0.4f; 

    private ChromaticAberration chromaticAberration;              
    private LensDistortion lensDistortion;                        
    private bool isEffectPlaying = false;
    private Tween timeScaleTween;
    private Tween postProcessTween; 

    void Awake()
    {
        if (globalVolume != null)
        {
            if (globalVolume.profile.TryGet<ChromaticAberration>(out var chromatic))
            {
                chromaticAberration = chromatic;
            }
            if (globalVolume.profile.TryGet<LensDistortion>(out var distortion))
            {
                lensDistortion = distortion;
            }
        }
    }

    void Start()
    {
        if (darkOverlay != null) darkOverlay.SetActive(false);
        ResetPostProcessing();
    }

    public void PlayPlayerHitEffect()
    {
        if (isEffectPlaying) return;
        StartCoroutine(HitEffectRoutine());
    }

    private IEnumerator HitEffectRoutine()
    {
        isEffectPlaying = true;

        if (timeScaleTween != null) timeScaleTween.Kill();
        if (postProcessTween != null) postProcessTween.Kill();

        if (darkOverlay != null) darkOverlay.SetActive(true);

        Time.timeScale = timeScaleAmount;
        if (chromaticAberration != null) chromaticAberration.intensity.value = maxChromaticIntensity;
        if (lensDistortion != null) lensDistortion.intensity.value = maxLensDistortionIntensity;

        if (SoundManager.instance != null)
        {
            SoundManager.instance.PlayHitPitchEffect(0.5f, effectDuration, restoreDuration, pitchDropDuration);
        }

        yield return new WaitForSecondsRealtime(effectDuration);

        if (darkOverlay != null) darkOverlay.SetActive(false);

        timeScaleTween = DOTween.To(() => Time.timeScale, x => Time.timeScale = x, 1f, restoreDuration)
            .SetUpdate(true) 
            .SetEase(Ease.OutCubic)
            .OnComplete(() => {
                isEffectPlaying = false;
            });

        float progress = 1f;
        postProcessTween = DOTween.To(() => progress, x => progress = x, 0f, restoreDuration)
            .SetUpdate(true)
            .SetEase(Ease.OutCubic)
            .OnUpdate(() => {
                if (chromaticAberration != null) 
                    chromaticAberration.intensity.value = progress * maxChromaticIntensity;
                
                if (lensDistortion != null) 
                    lensDistortion.intensity.value = progress * maxLensDistortionIntensity;
            })
            .OnComplete(() => {
                ResetPostProcessing();
            });
    }

    private void ResetPostProcessing()
    {
        if (chromaticAberration != null) chromaticAberration.intensity.value = 0f;
        if (lensDistortion != null) lensDistortion.intensity.value = 0f;
    }

    private void OnDestroy()
    {
        if (timeScaleTween != null) timeScaleTween.Kill();
        if (postProcessTween != null) postProcessTween.Kill();
    }
}