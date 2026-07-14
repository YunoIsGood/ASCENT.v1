using Unity.Cinemachine;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    private CinemachineImpulseSource source;
    
    [Header("넉백 설정")]
    public float knockbackForce = 15f; 
    public float knockbackDuration = 0.2f;

    void Start()
    {
        source = GetComponent<CinemachineImpulseSource>();
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if(!PlayerManager.Instance.isDamageable||GameManager.Instance.isShopActive) return;
            
                PlayerMovement.Instance.ApplyKnockback(Vector2.left, knockbackForce, knockbackDuration);
            

            PlayerManager.Instance.TakeDamage(10f);
            Debug.Log("데미지");

            if (source != null) source.GenerateImpulse();

            Destroy(gameObject);
        }
    }
}