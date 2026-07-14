using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening; 
using Unity.Cinemachine;
using TMPro;

public class BattleIntro : MonoBehaviour
{
    [Header("UI 연결")]
    public Image healthBar;
    public Image bossHealthBar; 
    public RectTransform leftBottomBar;
    public RectTransform rightTopBar;
    public TextMeshProUGUI bossNameText;

    [Header("페이즈별 이름 설정")]
    public string namePhase1 = "보스";
    public string namePhase2 = "화난 보스";
    public string namePhase3 = "각성한 보스";

    [Header("위치 설정")]
    public Vector2 leftBottomTargetPos; 
    public Vector2 rightTopTargetPos;   
    private Vector2 leftBottomOriginPos;
    private Vector2 rightTopOriginPos;

    [Header("카메라 설정")]
    public CinemachineCamera bossVCam; 

    [Header("보스 참조")]
    public Boss bossScript; 

    void Start()
    {
        PlayerMovement.Instance.SetControl(false);
        leftBottomOriginPos = leftBottomBar.anchoredPosition;
        rightTopOriginPos = rightTopBar.anchoredPosition;
    }

    public void StartBossBattle()
    {
        Debug.Log("로딩 종료: 보스전 인트로를 시작합니다.");
        PlayBattleIntro(1); 
    }

    public void PlayBattleIntro(int phase)
    {
        if (bossNameText != null)
        {
            bossNameText.text = phase switch {
                1 => namePhase1,
                2 => namePhase2,
                3 => namePhase3,
                _ => bossNameText.text
            };
        }

        StartCoroutine(IntroSequenceRoutine(phase));
    }

    private IEnumerator IntroSequenceRoutine(int phase)
{
    Glitch glitch = FindAnyObjectByType<Glitch>();
    if (glitch != null) glitch.isCutscenePaused = true;

    leftBottomBar.DOAnchorPos(leftBottomTargetPos, 0.5f).SetEase(Ease.OutCubic);
    rightTopBar.DOAnchorPos(rightTopTargetPos, 0.5f).SetEase(Ease.OutCubic);
    yield return new WaitForSeconds(0.4f);

    bossVCam.Priority = 30; 
    
    healthBar.gameObject.SetActive(true); 
    bossHealthBar.gameObject.SetActive(true); 
    
    yield return new WaitForSeconds(4.0f); 

    bossVCam.Priority = 0; 

    leftBottomBar.DOAnchorPos(leftBottomOriginPos, 0.5f).SetEase(Ease.InCubic);
    rightTopBar.DOAnchorPos(rightTopOriginPos, 0.5f).SetEase(Ease.InCubic);
    yield return new WaitForSeconds(0.5f);
    
    if (bossScript != null)
    {
        if (phase == 1) bossScript.StartCombat();
        else bossScript.ResumeCombat();
    }

    PlayerMovement.Instance.SetControl(true);
    if (glitch != null) glitch.isCutscenePaused = false;

    Debug.Log($"{phase}페이즈 연출 종료");
}
}