using UnityEngine;
using System.Collections;
using DG.Tweening; 

public class BossMeteorPattern : BossAttackBase
{
    

    [Header("운석 패턴 설정")]
    public GameObject meteorPrefab;
    public LineRenderer warningLinePrefab;  
    public Transform playerTransform;       
    
    [Header("타이밍 설정")]
    public int meteorCount = 6;             
    public float lineDrawDuration = 0.2f;  
    public float warningDuration = 0.4f;    
    public float dropDelay = 0.4f;         
    public float fallDuration = 0.8f;     
    
    [Tooltip("0으로 설정하면 무조건 플레이어 정위치(X축)를 관통합니다.")]
    public float randomRange = 3f;         

    [Header("모션 설정")]
    public Ease fallEase = Ease.InBack;    

    private Boss bossMain;

    void Start()
    {
        bossMain = GetComponentInParent<Boss>();
    }

    public override IEnumerator ExecuteAttack()
    {
        for (int i = 0; i < meteorCount; i++)
        {
            Vector3 centerPos = playerTransform != null ? playerTransform.position : transform.position;

            float cameraTopY = centerPos.y + 15f;    
            float cameraBottomY = centerPos.y - 15f;

            if (Camera.main != null)
            {
                cameraTopY = Camera.main.ViewportToWorldPoint(new Vector3(0.5f, 1f, 0f)).y + 2f;
                cameraBottomY = Camera.main.ViewportToWorldPoint(new Vector3(0.5f, 0f, 0f)).y - 2f;
            }

            float randomXOffset = Random.Range(-randomRange, randomRange);
            float targetX = centerPos.x + randomXOffset;

            Vector3 spawnPos = new Vector3(targetX, cameraTopY, 0f);
            Vector3 targetPos = new Vector3(targetX, cameraBottomY, 0f);

            LineRenderer line = null;
            if (warningLinePrefab != null)
            {
                line = Instantiate(warningLinePrefab);
                line.useWorldSpace = true;
                line.SetPosition(0, spawnPos);  
                line.SetPosition(1, spawnPos);  

                float drawElapsed = 0f;
                while (drawElapsed < lineDrawDuration)
                {
                    drawElapsed += Time.deltaTime;
                    float t = drawElapsed / lineDrawDuration;
                    Vector3 currentLineEnd = Vector3.Lerp(spawnPos, targetPos, t);
                    
                    if (line != null) line.SetPosition(1, currentLineEnd);
                    yield return null;
                }
                if (line != null) line.SetPosition(1, targetPos); 
            }

            yield return new WaitForSeconds(warningDuration);

            if (line != null) Destroy(line.gameObject);

            GameObject meteor = Instantiate(meteorPrefab, spawnPos, Quaternion.identity);
            if (bossMain != null) bossMain.RegisterProjectile(meteor);

            meteor.transform.DOMove(targetPos, fallDuration)
                .SetEase(fallEase)
                .SetLink(meteor)
                .OnComplete(() => {
                    Destroy(meteor);
                });

            yield return new WaitForSeconds(dropDelay);
        }
    }
}