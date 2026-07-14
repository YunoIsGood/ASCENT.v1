using UnityEngine;
using System.Collections;
using DG.Tweening;
using UnityEngine.UI;

public class BossBounce : BossAttackBase
{
    [Header("도탄 원반 설정")]
    public GameObject discPrefab;        
    public Transform playerTransform;    
    public float discSpeed = 12f;        
    public int maxBounceCount = 6;       
    public float discLifeTime = 5f;      

    [Header("⭐️ 경고 라인")]
    public LineRenderer warningLinePrefab;
    public float warningDuration = 0.6f;   

    private Boss bossMain;

    void Start()
    {
        bossMain = GetComponentInParent<Boss>();
    }

    public override IEnumerator ExecuteAttack()
    {
        if (playerTransform == null) yield break;

        Vector2 launchDirection = Random.insideUnitCircle.normalized;
        
        if (warningLinePrefab != null)
        {
            LineRenderer line = Instantiate(warningLinePrefab);
            line.useWorldSpace = true;
            line.SetPosition(0, transform.position);
            line.SetPosition(1, (Vector3)((Vector2)transform.position + launchDirection * 25f));
            
            Image lineImage = line.GetComponent<Image>();
            if (lineImage != null)
            {
                lineImage.DOFade(0.3f, 0.3f).SetLoops((int)(warningDuration / 0.3f), LoopType.Yoyo);
            }

            yield return new WaitForSeconds(warningDuration);
            Destroy(line.gameObject);
        }
        else
        {
            yield return new WaitForSeconds(warningDuration);
        }

        GameObject disc = Instantiate(discPrefab, transform.position, Quaternion.identity);
        if (bossMain != null) bossMain.RegisterProjectile(disc);

        StartCoroutine(UpdateDiscMovement(disc, launchDirection));

        yield return null;
    }

    private IEnumerator UpdateDiscMovement(GameObject disc, Vector2 initialDir)
    {
        Vector2 dir = initialDir;
        float elapsed = 0f;
        int bounceCount = 0;
        Camera mainCam = Camera.main;

        while (disc != null && elapsed < discLifeTime && bounceCount < maxBounceCount)
        {
            disc.transform.Translate(dir * discSpeed * Time.deltaTime, Space.World);
            disc.transform.Rotate(Vector3.forward * 500f * Time.deltaTime);

            if (mainCam != null)
            {
                Vector3 viewPos = mainCam.WorldToViewportPoint(disc.transform.position);

                if ((viewPos.x <= 0.02f && dir.x < 0) || (viewPos.x >= 0.98f && dir.x > 0))
                {
                    dir.x = -dir.x;
                    bounceCount++;
                }
                if ((viewPos.y <= 0.02f && dir.y < 0) || (viewPos.y >= 0.98f && dir.y > 0))
                {
                    dir.y = -dir.y;
                    bounceCount++;
                }
            }

            elapsed += Time.deltaTime;
            yield return null;
        }

        if (disc != null) Destroy(disc);
    }
}