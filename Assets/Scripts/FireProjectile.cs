using UnityEngine;

public class FireProjectile : Projectile 
{
    [Header("화염 폭발 데미지 설정")]
    [SerializeField] private float baseExplosionDamage = 10f;
    [SerializeField] private float goldMultiplier = 0.1f;

    protected override void HitTarget(Boss boss)
    {
        float finalExplosionDamage = baseExplosionDamage + (GameManager.Instance.CurrentGold * goldMultiplier);
        
        boss.TakeDamage(finalExplosionDamage);
        base.HitTarget(boss); 
    }
}