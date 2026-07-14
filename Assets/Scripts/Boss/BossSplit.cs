using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;

public class BossSplit : BossAttackBase
{
    [Header("분열탄 설정")]
    public GameObject bigProjectilePrefab;   
    public GameObject smallProjectilePrefab; 
    public Transform playerTransform;
    
    public float travelTime = 1.5f;           
    public int splitCount = 8;                
    public float splitBulletSpeed = 7f;       

    [Header("⭐️ 경고 라인 (라인 렌더러가 들어간 프리팹)")]
    public LineRenderer warningLinePrefab;
    public float drawDuration = 0.5f;    

    private Boss bossMain;

    void Start() { bossMain = GetComponentInParent<Boss>(); }

    public override IEnumerator ExecuteAttack()
    {
        Vector3 startPos = transform.position;
        Vector3 targetPos = playerTransform != null ? playerTransform.position : startPos + (Vector3.down * 5f);

        yield return StartCoroutine(DrawWarningLine(startPos, targetPos, drawDuration));

        GameObject bigProj = Instantiate(bigProjectilePrefab, startPos, Quaternion.identity);
        if (bossMain != null) bossMain.RegisterProjectile(bigProj);

        bool isReached = false;
        bigProj.transform.DOMove(targetPos, travelTime).SetEase(Ease.OutCubic).OnComplete(() => isReached = true);
        
        yield return new WaitUntil(() => isReached || bigProj == null);

        if (bigProj == null)
        {
            yield break;
        }

        Vector3 splitPos = bigProj.transform.position;
        yield return StartCoroutine(DrawRadialWarningLines(splitPos, drawDuration));

        if (bigProj != null)
        {
            Destroy(bigProj);
        }

        for (int i = 0; i < splitCount; i++)
        {
            float angle = i * (360f / splitCount);
            Vector2 dir = new Vector2(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad));
            GameObject smallProj = Instantiate(smallProjectilePrefab, splitPos, Quaternion.identity);
            
            Destroy(smallProj, 3f); 

            if (smallProj.TryGetComponent(out Rigidbody2D rb)) rb.linearVelocity = dir * splitBulletSpeed;
            if (bossMain != null) bossMain.RegisterProjectile(smallProj);
        }
    }

    IEnumerator DrawWarningLine(Vector3 start, Vector3 end, float duration)
    {
        LineRenderer line = Instantiate(warningLinePrefab);
        line.positionCount = 2;
        float elapsed = 0;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            line.SetPosition(0, start);
            line.SetPosition(1, Vector3.Lerp(start, end, t));
            yield return null;
        }
        Destroy(line.gameObject);
    }

    IEnumerator DrawRadialWarningLines(Vector3 center, float duration)
    {
        List<LineRenderer> lines = new List<LineRenderer>();
        for (int i = 0; i < splitCount; i++)
        {
            LineRenderer line = Instantiate(warningLinePrefab);
            line.positionCount = 2;
            lines.Add(line);
        }

        float elapsed = 0;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            for (int i = 0; i < splitCount; i++)
            {
                float angle = i * (360f / splitCount);
                Vector3 dir = new Vector3(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad));
                lines[i].SetPosition(0, center);
                lines[i].SetPosition(1, center + dir * (12f * t)); 
            }
            yield return null;
        }
        foreach (var line in lines) Destroy(line.gameObject);
    }
}