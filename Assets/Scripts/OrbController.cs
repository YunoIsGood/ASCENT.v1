using UnityEngine;

public class OrbController : MonoBehaviour
{
    public OrbData data { get; private set; }
    public int currentLevel { get; private set; } = 1; 

    private float globalDamageModifier = 1f;
    private float globalSpeedModifier = 1f;
    private float attackTimer;
    private Transform targetBoss;

    public void Initialize(OrbData orbData)
    {
        data = orbData;
        
        attackTimer = 999f; 
        
        if (data.orbPrefab != null)
        {
            GameObject graphic = Instantiate(data.orbPrefab, transform);
            graphic.transform.localPosition = Vector3.zero;
        }
        else
        {
            Debug.LogWarning($"{data.orbName}의 구체 프리팹(Orb Prefab)이 비어있습니다! 인스펙터를 확인하세요.");
        }
    }

    public void LevelUp()
    {
        currentLevel++;
        transform.localScale = Vector3.one * (1f + (currentLevel - 1) * 0.2f);
    }

    public void UpdateGlobalModifiers(float dmgMod, float spdMod)
    {
        globalDamageModifier = dmgMod;
        globalSpeedModifier = spdMod;
    }

    void Update()
    {
        float currentCooldown = data.baseAttackSpeed / globalSpeedModifier;
        if (attackTimer < currentCooldown)
        {
            attackTimer += Time.deltaTime;
        }

        FindBoss();
        
        if (targetBoss == null) return;

        if (attackTimer >= currentCooldown)
        {
            Attack();
            attackTimer = 0f;
        }
    }

    void FindBoss()
    {
        GameObject bossObj = GameObject.FindWithTag("Boss");
        if (bossObj != null)
        {
            targetBoss = bossObj.transform;
        }
        else
        {
            targetBoss = null; 
        }
    }

    void Attack()
    {
        if (data.projectilePrefab != null)
        {
            GameObject proj = Instantiate(data.projectilePrefab, transform.position, Quaternion.identity);
            Projectile projectileScript = proj.GetComponent<Projectile>();
            
            if (projectileScript != null)
            {
                float levelMultiplier = 1f;
                if (currentLevel == 2) levelMultiplier = 4.0f;
                else if (currentLevel >= 3) levelMultiplier = 7.0f;
                
                float finalDamage = data.baseDamage * levelMultiplier * globalDamageModifier;
                
                projectileScript.Launch(targetBoss, finalDamage);
            }
        }
    }
}