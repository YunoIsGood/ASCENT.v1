using UnityEngine;
using DG.Tweening;

public class Projectile : MonoBehaviour
{
    private Transform target;
    private float damage;
    
    [Header("이동 설정")]
    [SerializeField] private float maxSpeed = 80f; 
    private float currentSpeed;
    private bool isHoming;
    private bool hasHit;

    [Header("이펙트 설정")]
    [SerializeField] private GameObject hitEffectPrefab; 

    private Transform myTransform;
    private const float ACCELERATION_SPEED = 8f;
    private const float ROTATION_TIME = 0.15f;

    private void Awake()
    {
        myTransform = transform;
    }

    public void Launch(Transform targetBoss, float finalDamage)
    {
        if (targetBoss == null)
        {
            Destroy(gameObject);
            return;
        }

        target = targetBoss;
        damage = finalDamage;
        isHoming = false;
        hasHit = false;

        myTransform.localScale = Vector3.zero;
        myTransform.DOScale(Vector3.one, 0.2f).SetEase(Ease.OutBack);

        Vector3 currentPos = myTransform.position;
        Vector3 randomOffset = currentPos + new Vector3(Random.Range(-1.0f, 1.0f), Random.Range(0.5f, 1.5f), 0f);
        
        Vector2 direction = ((Vector2)target.position - (Vector2)randomOffset).normalized;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        myTransform.DORotate(new Vector3(0, 0, angle), ROTATION_TIME).SetEase(Ease.OutQuad);

        myTransform.DOMove(randomOffset, ROTATION_TIME)
            .SetEase(Ease.OutSine)
            .OnComplete(StartHoming);

        Destroy(gameObject, 5f);
    }

    private void StartHoming()
    {
        isHoming = true;
        currentSpeed = maxSpeed * 0.6f; 
    }

    private void Update()
    {
        if (!isHoming || hasHit) return;
        if (target == null)
        {
            Destroy(gameObject);
            return;
        }

        currentSpeed = Mathf.Lerp(currentSpeed, maxSpeed, Time.deltaTime * ACCELERATION_SPEED);
        
        Vector3 targetPos = target.position;
        myTransform.position = Vector3.MoveTowards(myTransform.position, targetPos, currentSpeed * Time.deltaTime);

        Vector2 direction = ((Vector2)targetPos - (Vector2)myTransform.position).normalized;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        myTransform.rotation = Quaternion.Euler(0, 0, angle);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (hasHit || !isHoming) return;

        if (collision.CompareTag("Boss") && collision.TryGetComponent<Boss>(out var boss))
        {
            HitTarget(boss);
        }
    }

    protected virtual void HitTarget(Boss boss)
    {
        hasHit = true;
        boss.TakeDamage(damage);

        if (hitEffectPrefab != null)
        {
            Instantiate(hitEffectPrefab, myTransform.position, Quaternion.identity);
        }

        myTransform.DOKill();
        myTransform.DOScale(Vector3.zero, 0.1f)
            .SetEase(Ease.InBack)
            .OnComplete(() => Destroy(gameObject));
    }

    private void OnDestroy()
    {
        myTransform.DOKill();
    }
}