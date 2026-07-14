using System.Collections;
using UnityEngine;

public class AutoExpITem : MonoBehaviour
{
    [Tooltip("몇 초마다 경험치")]
    public float intervalSeconds = 1f; 
    
    [Tooltip("한 번에 줄 경험치 양")]
    public float expAmount = 5f;

    private Coroutine expCoroutine;

    private void OnEnable()
    {
        expCoroutine = StartCoroutine(GenerateExpRoutine());
    }

    private void OnDisable()
    {
        if (expCoroutine != null)
        {
            StopCoroutine(expCoroutine);
        }
    }

    private IEnumerator GenerateExpRoutine()
    {
        WaitForSeconds delay = new WaitForSeconds(intervalSeconds);

        while (true)
        {
            yield return delay;
            GiveExp();
        }
    }

    private void GiveExp()
    {
        if (LevelManager.Instance != null)
        {
            LevelManager.Instance.AddExp(expAmount);
        }
        else
        {
            Debug.LogWarning("씬에 LevelManager가 존재하지 않습니다!");
        }
    }
}