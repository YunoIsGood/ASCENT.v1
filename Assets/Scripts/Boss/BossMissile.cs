using UnityEngine;
using System.Collections;

public class BossMissile : BossAttackBase
{
    [Header("유도탄 설정")]
    public GameObject missilePrefab;
    public Transform playerTransform;
    public int missileCount = 3;           
    public float fireDelay = 0.8f;         
    
    [Header("이동 설정")]
    public float missileSpeed = 6f;        
    public float rotateSpeed = 120f;       
    public float lifeTime = 5f;            

    [Header("⭐️ 경고 라인")]
    public LineRenderer warningLinePrefab;
    public float warningDuration = 0.5f;   

    private Boss bossMain;

    void Start()
    {
        bossMain = GetComponentInParent<Boss>();
    }

    public override IEnumerator ExecuteAttack()
    {
        if (playerTransform == null) yield break;

        for (int i = 0; i < missileCount; i++)
        {
            if (warningLinePrefab != null)
            {
                Vector2 initialDirection = (Vector2)playerTransform.position - (Vector2)transform.position;
                float initialAngle = Mathf.Atan2(initialDirection.y, initialDirection.x) * Mathf.Rad2Deg;
                
                LineRenderer line = Instantiate(warningLinePrefab);
                line.useWorldSpace = true;
                line.SetPosition(0, transform.position);
                line.SetPosition(1, (Vector3)((Vector2)transform.position + initialDirection.normalized * 20f));

                StartCoroutine(DestroyLineAfterDelay(line, warningDuration));
            }

            yield return new WaitForSeconds(fireDelay * 0.3f); 
        }

        yield return new WaitForSeconds(warningDuration);

        for (int i = 0; i < missileCount; i++)
        {
            Vector2 initialDirection = (Vector2)playerTransform.position - (Vector2)transform.position;
            float initialAngle = Mathf.Atan2(initialDirection.y, initialDirection.x) * Mathf.Rad2Deg;
            Quaternion spawnRotation = Quaternion.Euler(0, 0, initialAngle);

            GameObject missile = Instantiate(missilePrefab, transform.position, spawnRotation);

            if (bossMain != null) bossMain.RegisterProjectile(missile);

            StartCoroutine(HomingRoutine(missile));
            
            yield return new WaitForSeconds(fireDelay);
        }
    }

    private IEnumerator HomingRoutine(GameObject missile)
    {
        float elapsed = 0f;

        while (missile != null && elapsed < lifeTime)
        {
            if (playerTransform != null)
            {
                Vector2 direction = (Vector2)playerTransform.position - (Vector2)missile.transform.position;
                direction.Normalize();

                float targetAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
                Quaternion targetRotation = Quaternion.Euler(0, 0, targetAngle);

                missile.transform.rotation = Quaternion.RotateTowards(missile.transform.rotation, targetRotation, rotateSpeed * Time.deltaTime);
            }

            missile.transform.Translate(Vector3.right * missileSpeed * Time.deltaTime, Space.Self);

            elapsed += Time.deltaTime;
            yield return null;
        }

        if (missile != null) Destroy(missile);
    }

    private IEnumerator DestroyLineAfterDelay(LineRenderer line, float delay)
    {
        yield return new WaitForSeconds(delay);
        if (line != null) Destroy(line.gameObject);
    }
}