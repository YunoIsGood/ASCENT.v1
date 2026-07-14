using UnityEngine;

public class TutoOrb : MonoBehaviour
{
    [Header("공전 대상")]
    public Transform target;          // 플레이어의 Transform을 할당합니다.

    [Header("공전 설정")]
    public float radius = 2.0f;       // 공전 반지름 (거리)
    public float speed = 50.0f;       // 공전 속도 (도/초)
    public bool clockwise = true;     // 시계 방향 여부

    private float currentAngle = 0.0f; // 현재 각도

    void Start()
    {
        if (target == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                target = player.transform;
            }
            else
            {
                Debug.LogWarning("공전할 대상(Target)이 지정되지 않았고, 'Player' 태그를 가진 오브젝트도 없습니다.");
            }
        }
    }

    void Update()
    {
        if (target == null) return;

        float direction = clockwise ? -1.0f : 1.0f;
        currentAngle += speed * direction * Time.deltaTime;

        currentAngle %= 360.0f;

        float radian = currentAngle * Mathf.Deg2Rad;

        float x = target.position.x + Mathf.Cos(radian) * radius;
        float y = target.position.y + Mathf.Sin(radian) * radius;

        transform.position = new Vector3(x, y, transform.position.z);
    }
}