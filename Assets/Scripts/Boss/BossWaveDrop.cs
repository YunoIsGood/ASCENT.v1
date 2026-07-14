using UnityEngine;
using System.Collections;

public class BossWaveDrop : BossAttackBase
{
    [Header("지그재그 낙하탄 설정")]
    public GameObject dropPrefab;
    public Transform playerTransform;
    public int dropCount = 5;              // 떨어뜨릴 투사체 개수
    public float fireDelay = 0.3f;         // 생성 간격

    [Header("이동 설정")]
    public float fallSpeed = 5f;           // 아래로 떨어지는 속도
    public float waveFrequency = 5f;       // 좌우로 흔들리는 속도 (주파수)
    public float waveAmplitude = 3f;       // 좌우로 흔들리는 폭 (진폭)
    public float heightOffset = 10f;       // 플레이어 기준 얼마나 높은 곳에서 생성할지

    private Boss bossMain;

    void Start()
    {
        bossMain = GetComponentInParent<Boss>();
    }

    public override IEnumerator ExecuteAttack()
    {
        if (playerTransform == null) yield break;

        for (int i = 0; i < dropCount; i++)
        {
            Vector3 spawnPos = playerTransform.position + Vector3.up * heightOffset;
            spawnPos.x += Random.Range(-2f, 2f);

            GameObject dropProj = Instantiate(dropPrefab, spawnPos, Quaternion.identity);
            if (bossMain != null) bossMain.RegisterProjectile(dropProj);

            StartCoroutine(SineWaveRoutine(dropProj));

            yield return new WaitForSeconds(fireDelay);
        }
    }

    private IEnumerator SineWaveRoutine(GameObject proj)
    {
        Vector3 startPos = proj.transform.position;
        float elapsed = 0f;

        while (proj != null && elapsed < 6f)
        {
            elapsed += Time.deltaTime;

            float newY = startPos.y - (fallSpeed * elapsed);
            float newX = startPos.x + Mathf.Sin(elapsed * waveFrequency) * waveAmplitude;

            proj.transform.position = new Vector3(newX, newY, proj.transform.position.z);

            yield return null;
        }

        if (proj != null) Destroy(proj);
    }
}