using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;

public class BossClockPattern : BossAttackBase
{

    [Header("패턴 설정")]
    public int laserCount = 12;
    public float spawnDistance = 15f;
    
    public float lineDrawDuration = 0.2f;
    public float lineDelay = 0.08f;
    
    public float warningDuration = 0.6f;
    
    public float fireDelay = 0.08f;
    public float moveDuration = 1.0f;
    public float projectileLifeTime = 0.5f;
    public Ease easeType = Ease.InQuad;

    [Header("프리팹 연결")]
    public LineRenderer warningLinePrefab;
    public GameObject projectilePrefab;

    private Boss bossMain;

    void Start()
    {
        bossMain = GetComponentInParent<Boss>();
    }

    public override IEnumerator ExecuteAttack()
    {

        List<LineRenderer> activeLines = new List<LineRenderer>();
        Vector2[] localEndPositions = new Vector2[laserCount];

        for (int i = 0; i < laserCount; i++)
        {
            if (i != 6)
            {
               float angle = 90f - (i * (360f / laserCount));
            Vector2 dir = new Vector2(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad));

            localEndPositions[i] = dir * spawnDistance;

            if (warningLinePrefab != null)
            {
                LineRenderer line = Instantiate(warningLinePrefab, transform);
                
                line.transform.localPosition = Vector3.zero;
                line.transform.localRotation = Quaternion.identity;
                
                line.transform.localScale = new Vector3(
                    Mathf.Abs(1f / transform.localScale.x), 
                    Mathf.Abs(1f / transform.localScale.y), 
                    1f
                );
                
                line.useWorldSpace = false; 
                line.SetPosition(0, Vector3.zero); 
                line.SetPosition(1, Vector3.zero);
                activeLines.Add(line);

                Vector3 targetLocalEnd = localEndPositions[i];
                
                DOTween.To(() => line.GetPosition(1), x => line.SetPosition(1, x), targetLocalEnd, lineDrawDuration)
                    .SetEase(Ease.OutQuad)
                    .SetLink(line.gameObject); 
            }
            }

            yield return new WaitForSeconds(lineDelay);
        }

        yield return new WaitForSeconds(warningDuration);

        for (int i = 0; i < laserCount; i++)
        {
            if (i < activeLines.Count && activeLines[i] != null)
            {
                Destroy(activeLines[i].gameObject);
            }

            if (projectilePrefab != null)
            {
                Vector2 moveDir = localEndPositions[i].normalized;
                float rotZ = Mathf.Atan2(moveDir.y, moveDir.x) * Mathf.Rad2Deg;
                Quaternion rotation = Quaternion.Euler(0, 0, rotZ);

                GameObject proj = Instantiate(projectilePrefab, transform);
                
                proj.transform.localPosition = Vector3.zero;
                proj.transform.localRotation = rotation;
                
                proj.transform.localScale = new Vector3(
                    Mathf.Abs(1f / transform.localScale.x), 
                    Mathf.Abs(1f / transform.localScale.y), 
                    1f
                );

                if (bossMain != null) bossMain.RegisterProjectile(proj);

                proj.transform.DOLocalMove(localEndPositions[i], moveDuration)
                    .SetEase(easeType)
                    .SetLink(proj);

                Destroy(proj, projectileLifeTime);
            }

            yield return new WaitForSeconds(fireDelay);
        }

        foreach (var line in activeLines)
        {
            if (line != null) Destroy(line.gameObject);
        }
    }
}