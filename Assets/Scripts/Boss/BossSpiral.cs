using UnityEngine;
using System.Collections;
using DG.Tweening;
using UnityEngine.UI;

public class BossSpiral : BossAttackBase
{
    [Header("나선형 탄막 설정")]
    public GameObject projectilePrefab;
    public int waves = 8;                 
    public int bulletsPerWave = 6;        
    public float delayBetweenWaves = 0.2f;
    public float angleOffsetPerWave = 15f;
    public float bulletSpeed = 5f;        

    [Header("⭐️ 경고 라인")]
    public LineRenderer warningLinePrefab;
    public float warningDuration = 0.4f;   // 경고 표시 시간

    private Boss bossMain;

    void Start()
    {
        bossMain = GetComponentInParent<Boss>();
    }

    public override IEnumerator ExecuteAttack()
    {
        float currentAngle = 0f;

        for (int i = 0; i < waves; i++)
        {
            if (warningLinePrefab != null && i == 0) 
            {
                for (int j = 0; j < bulletsPerWave; j++)
                {
                    float angle = currentAngle + (j * (360f / bulletsPerWave));
                    Vector2 direction = new Vector2(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad));

                    LineRenderer line = Instantiate(warningLinePrefab);
                    line.useWorldSpace = true;
                    line.SetPosition(0, transform.position);
                    line.SetPosition(1, (Vector3)((Vector2)transform.position + direction * 18f));

                    Image lineImage = line.GetComponent<Image>();
                    if (lineImage != null)
                    {
                        lineImage.DOFade(0.2f, warningDuration * 0.8f);
                    }

                    Destroy(line.gameObject, warningDuration);
                }

                yield return new WaitForSeconds(warningDuration);
            }
            else if (i > 0)
            {
                yield return new WaitForSeconds(warningDuration * 0.5f); 
            }

            for (int j = 0; j < bulletsPerWave; j++)
            {
                float angle = currentAngle + (j * (360f / bulletsPerWave));
                Vector2 direction = new Vector2(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad));

                GameObject proj = Instantiate(projectilePrefab, transform.position, Quaternion.identity);
                
                float rotZ = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
                proj.transform.rotation = Quaternion.Euler(0, 0, rotZ);

                if (bossMain != null) bossMain.RegisterProjectile(proj);

                if (proj.TryGetComponent(out Rigidbody2D rb))
                {
                    rb.linearVelocity = direction * bulletSpeed; 
                }
            }

            currentAngle += angleOffsetPerWave;
            yield return new WaitForSeconds(delayBetweenWaves);
        }
    }
}