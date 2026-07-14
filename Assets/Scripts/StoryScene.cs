using UnityEngine;
using DG.Tweening; // DOTween 필수
using System.Collections.Generic;
using System.Collections;
using UnityEngine.SceneManagement; // 코루틴(IEnumerator) 사용을 위해 추가

public class FadeStoryController : MonoBehaviour
{
    [Header("스토리 컷씬들 (CanvasGroup)")]
    public List<CanvasGroup> storyScenes; 
    
    [Header("설정")]
    public float fadeDuration = 1.0f;    
    public float displayDuration = 3.0f; 
    
    private int currentIndex = 0;
    private Coroutine autoTimerCoroutine;

    void Start()
    {
        SoundManager.instance.PlayBGM("Story");
        foreach (var cg in storyScenes)
        {
            cg.alpha = 0;
            cg.blocksRaycasts = false; 
            cg.gameObject.SetActive(false); 
        }

        if (storyScenes.Count > 0)
        {
            ShowScene(0);
        }
    }

    public void NextScene()
    {
        if (currentIndex + 1 < storyScenes.Count)
        {
            CanvasGroup currentCG = storyScenes[currentIndex];
            currentCG.DOFade(0, fadeDuration).OnComplete(() => {
                currentCG.gameObject.SetActive(false);
                
                currentIndex++;
                ShowScene(currentIndex);
            });
        }
        else
        {
            SceneManager.LoadScene("Game");
        }
    }

    void ShowScene(int index)
    {
        CanvasGroup nextCG = storyScenes[index];
        nextCG.gameObject.SetActive(true);
        nextCG.blocksRaycasts = true;
        
        nextCG.DOFade(1, fadeDuration).OnComplete(() => {
            
            autoTimerCoroutine = StartCoroutine(AutoAdvanceTimer());
        });
    }

    IEnumerator AutoAdvanceTimer()
    {
        yield return new WaitForSeconds(displayDuration);
        NextScene();
    }
}