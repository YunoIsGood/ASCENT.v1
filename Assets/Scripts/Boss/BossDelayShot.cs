using UnityEngine;
using System.Collections;
using DG.Tweening;

public class BossDelayShot : BossAttackBase
{
    [Header("시간차 돌진탄 설정")]
    public GameObject stingerPrefab;        
    public Transform playerTransform;
    
    public int projectileCount = 4;        
    public float spawnRadius = 4f;        
    public float delayBeforeRush = 0.5f; 
    public float rushSpeed = 40f;        

    [Header("⭐️ 경고 라인 설정")]
    public LineRenderer warningLinePrefab;
    public float drawDuration = 0.2f;      
    public float lineWidth = 0.05f;        

    [Tooltip("체크하면 플레이어 위치까지만 선을 그리고, 해제하면 아래의 최대 길이만큼 뚫고 지나갑니다.")]
    public bool drawToPlayerOnly = false;  
    public float maxLineLength = 60f;      

    private Boss bossMain;

    void Start() { bossMain = GetComponentInParent<Boss>(); }

    public override IEnumerator ExecuteAttack()
    {
        if (playerTransform == null) yield break;

        LineRenderer[] lines = new LineRenderer[projectileCount];
        Vector3[] spawnPositions = new Vector3[projectileCount];

        for (int i = 0; i < projectileCount; i++)
        {
            Vector2 randomOffset = Random.insideUnitCircle.normalized * spawnRadius;
            spawnPositions[i] = transform.position + new Vector3(randomOffset.x, randomOffset.y, 0f);
            
            lines[i] = Instantiate(warningLinePrefab);
            
            lines[i].startWidth = lineWidth;
            lines[i].endWidth = lineWidth;
            
            lines[i].positionCount = 2;
            lines[i].SetPosition(0, spawnPositions[i]);
            lines[i].SetPosition(1, spawnPositions[i]); 
        }

        // 싸악 그려지는 루프
        float elapsed = 0;
        while (elapsed < drawDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / drawDuration;
            for (int i = 0; i < projectileCount; i++)
            {
                Vector3 startPos = spawnPositions[i];
                Vector3 playerPos = playerTransform.position;
                Vector3 dir = (playerPos - startPos).normalized;

                float targetLength = drawToPlayerOnly ? Vector3.Distance(startPos, playerPos) : maxLineLength;

                lines[i].SetPosition(1, startPos + dir * (targetLength * t));
            }
            yield return null;
        }

        yield return new WaitForSeconds(0.1f); 
        foreach (var line in lines) if (line != null) Destroy(line.gameObject);

        GameObject[] stingers = new GameObject[projectileCount];
        for (int i = 0; i < projectileCount; i++)
        {
            stingers[i] = Instantiate(stingerPrefab, spawnPositions[i], Quaternion.identity);
            if (bossMain != null) bossMain.RegisterProjectile(stingers[i]);
            RotateToPlayer(stingers[i]);
        }

        float aimElapsed = 0f;
        while (aimElapsed < delayBeforeRush)
        {
            aimElapsed += Time.deltaTime;
            for (int i = 0; i < projectileCount; i++)
                if (stingers[i] != null) RotateToPlayer(stingers[i]);
            yield return null;
        }

        // 3. 돌진 발사
        for (int i = 0; i < projectileCount; i++)
        {
            if (stingers[i] != null) StartCoroutine(RushRoutine(stingers[i]));
        }
    }

    private void RotateToPlayer(GameObject target)
    {
        if (playerTransform == null || target == null) return;
        Vector2 dir = (playerTransform.position - target.transform.position).normalized;
        target.transform.rotation = Quaternion.Euler(0, 0, Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg);
    }

    private IEnumerator RushRoutine(GameObject proj)
    {
        float t = 0f;
        while (proj != null && t < 3f)
        {
            proj.transform.Translate(Vector3.right * rushSpeed * Time.deltaTime, Space.Self);
            t += Time.deltaTime;
            yield return null;
        }
        if (proj != null) Destroy(proj);
    }
}