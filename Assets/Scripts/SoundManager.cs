using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio; 
using System.Collections;
using DG.Tweening; 

public class SoundManager : MonoBehaviour
{
    public static SoundManager instance;

    [Header("Audio Mixer")]
    [SerializeField] private AudioMixer audioMixer; 
    [SerializeField] private AudioMixerGroup bgmGroup;
    [SerializeField] private AudioMixerGroup sfxGroup;

    [Header("Filter Settings")]
    [SerializeField] private float blurTransitionDuration = 0.3f; 

    private AudioSource audioBgm;
    private AudioSource audioSfx;
    private AudioSource audioPitchedSfx; // ⭐️ 피치 조절 전용 오디오 소스 추가

    private Dictionary<string, AudioClip> bgmContainer = new Dictionary<string, AudioClip>();
    private Dictionary<string, AudioClip> sfxContainer = new Dictionary<string, AudioClip>();

    private Coroutine filterCoroutine; 
    private Tween bgmPitchTween;      

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            
            InitSoundChannels(); 
            LoadAllSounds(); 
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        StartCoroutine(InitVolumeRoutine());
    }

    private IEnumerator InitVolumeRoutine()
    {
        yield return new WaitForSecondsRealtime(0.2f);
        yield return null; 

        SetMasterVolume(0.5f);
        SetBGMVolume(0.5f);
        SetSFXVolume(0.5f);
        
        if (audioMixer != null) audioMixer.SetFloat("BGMLowPass", 22000f);
        
        Debug.Log("시작 볼륨 0.5 및 BGM 필터 초기화 완료");
    }

    private void InitSoundChannels()
    {
        if (audioBgm == null) audioBgm = gameObject.AddComponent<AudioSource>();
        if (audioSfx == null) audioSfx = gameObject.AddComponent<AudioSource>();
        if (audioPitchedSfx == null) audioPitchedSfx = gameObject.AddComponent<AudioSource>(); 

        audioBgm.loop = true; 

        audioBgm.spatialBlend = 0f;
        audioSfx.spatialBlend = 0f;
        audioPitchedSfx.spatialBlend = 0f; 

        if (bgmGroup != null) audioBgm.outputAudioMixerGroup = bgmGroup;
        if (sfxGroup != null) audioSfx.outputAudioMixerGroup = sfxGroup;
        if (sfxGroup != null) audioPitchedSfx.outputAudioMixerGroup = sfxGroup; 
    }

    private void LoadAllSounds()
    {
        AudioClip[] bgmClips = Resources.LoadAll<AudioClip>("Sounds/BGM");
        foreach (AudioClip clip in bgmClips)
        {
            bgmContainer[clip.name] = clip;
        }

        AudioClip[] sfxClips = Resources.LoadAll<AudioClip>("Sounds/SFX");
        foreach (AudioClip clip in sfxClips)
        {
            sfxContainer[clip.name] = clip;
        }

        Debug.Log($"[SoundManager] 로드 완료 - BGM: {bgmContainer.Count}개, SFX: {sfxContainer.Count}개");
    }

    public void PlayBGM(string clipName)
    {
        if (!bgmContainer.ContainsKey(clipName))
        {
            Debug.LogWarning($"[SoundManager] BGM 파일을 찾을 수 없음: {clipName}");
            return;
        }

        if (audioBgm.isPlaying && audioBgm.clip == bgmContainer[clipName]) return;

        audioBgm.clip = bgmContainer[clipName];
        audioBgm.Play();
    }

    public void StopBGM()
    {
        audioBgm.Stop();
    }

    public void PlaySFX(string clipName)
    {
        if (!sfxContainer.ContainsKey(clipName))
        {
            Debug.LogWarning($"[SoundManager] SFX 파일을 찾을 수 없음: {clipName}");
            return;
        }

        audioSfx.PlayOneShot(sfxContainer[clipName]);
    }

    public void PlayPitchedSFX(string clipName, float pitch)
    {
        if (!sfxContainer.ContainsKey(clipName))
        {
            Debug.LogWarning($"[SoundManager] SFX 파일을 찾을 수 없음: {clipName}");
            return;
        }

        audioPitchedSfx.pitch = pitch;
        audioPitchedSfx.PlayOneShot(sfxContainer[clipName]);
    }

    #region ★ 볼륨 조절 기능

    private float LinearToDecibel(float value)
    {
        if (value <= 0.0001f) return -80f; 
        return (Mathf.Log10(value) * 20f) + 6f; 
    }

    public void SetMasterVolume(float volume)
    {
        if (audioMixer == null) return;
        audioMixer.SetFloat("MasterVol", LinearToDecibel(volume));
    }

    public void SetBGMVolume(float volume)
    {
        if (audioMixer == null) return;
        audioMixer.SetFloat("BGMVol", LinearToDecibel(volume));
    }

    public void SetSFXVolume(float volume)
    {
        if (audioMixer == null) return;
        audioMixer.SetFloat("SFXVol", LinearToDecibel(volume));
    }

    #endregion

    #region 🎧 ★ BGM 먹먹한 효과 (증강 선택 창 연동용)

    public void SetBGMBlur(bool isMuffled)
    {
        if (audioMixer == null) return;

        if (filterCoroutine != null) StopCoroutine(filterCoroutine);

        if (isMuffled)
        {
            audioMixer.SetFloat("BGMLowPass", 800f);
        }
        else
        {
            filterCoroutine = StartCoroutine(AnimateLowPass(22000f));
        }
    }

    private IEnumerator AnimateLowPass(float targetFrequency)
    {
        audioMixer.GetFloat("BGMLowPass", out float currentFreq);
        float time = 0f;

        while (time < blurTransitionDuration)
        {
            time += Time.unscaledDeltaTime; 
            
            float t = time / blurTransitionDuration;
            t = Mathf.SmoothStep(0f, 1f, t);

            float newFreq = Mathf.Lerp(currentFreq, targetFrequency, t);
            
            audioMixer.SetFloat("BGMLowPass", newFreq);
            yield return null;
        }

        audioMixer.SetFloat("BGMLowPass", targetFrequency);
    }

    #endregion

    #region ⏳ ★ 피격 시 BGM 시간 느려짐 연출

    public void PlayHitPitchEffect(float slowPitch, float stopDuration, float restoreDuration, float startDropDuration = 0.05f)
    {
        if (bgmPitchTween != null) bgmPitchTween.Kill();
        
        StartCoroutine(HitPitchRoutine(slowPitch, stopDuration, restoreDuration, startDropDuration));
    }

    private IEnumerator HitPitchRoutine(float slowPitch, float stopDuration, float restoreDuration, float startDropDuration)
    {
        bgmPitchTween = DOTween.To(() => audioBgm.pitch, x => audioBgm.pitch = x, slowPitch, startDropDuration)
            .SetUpdate(true)
            .SetEase(Ease.OutQuad);

        yield return new WaitForSecondsRealtime(startDropDuration);
        float remainingStopDuration = Mathf.Max(0f, stopDuration - startDropDuration);
        if (remainingStopDuration > 0f)
        {
            yield return new WaitForSecondsRealtime(remainingStopDuration);
        }

        bgmPitchTween = DOTween.To(() => audioBgm.pitch, x => audioBgm.pitch = x, 1f, restoreDuration)
            .SetUpdate(true)
            .SetEase(Ease.OutCubic);
    }

    private void OnDestroy()
    {
        if (bgmPitchTween != null) bgmPitchTween.Kill();
    }

    #endregion
}