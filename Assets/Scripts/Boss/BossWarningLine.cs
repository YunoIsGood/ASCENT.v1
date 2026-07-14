using UnityEngine;
using System.Collections;

public class BossWarningLine : BossAttackBase
{
    public Transform player;
    public GameObject projectilePrefab; 
    public LineRenderer warningLine;    
    public float maxRange = 100f;      
    public int bulletSpeed;

    void Awake()
    {
        if (warningLine != null) warningLine.enabled = false;
    }

    public override IEnumerator ExecuteAttack()
    {
        if (player == null) yield break;

        Vector2 direction = ((Vector2)player.position - (Vector2)transform.position).normalized;
        Vector2 targetPoint = (Vector2)transform.position + (direction * maxRange);

        yield return StartCoroutine(DrawAndShoot(targetPoint, direction));
    }

    IEnumerator DrawAndShoot(Vector2 targetPoint, Vector2 direction)
    {
        warningLine.enabled = true;
        float time = 0;
        
        float currentZ = transform.position.z; 

        while (time < 1f)
        {
            time += Time.deltaTime * 3f;
            Vector3 currentBossPos = new Vector3(transform.position.x, transform.position.y, currentZ);
            warningLine.SetPosition(0, currentBossPos); 
            
            Vector3 currentLineEnd = Vector3.Lerp(currentBossPos, new Vector3(targetPoint.x, targetPoint.y, currentZ), time);
            warningLine.SetPosition(1, currentLineEnd);
            
            yield return null;
        }

        float delayTimer = 0f;
        while (delayTimer < 0.5f)
        {
            delayTimer += Time.deltaTime;
            
            Vector3 currentBossPos = new Vector3(transform.position.x, transform.position.y, currentZ);
            warningLine.SetPosition(0, currentBossPos);
            
            Vector2 currentTargetPoint = (Vector2)transform.position + (direction * maxRange);
            warningLine.SetPosition(1, new Vector3(currentTargetPoint.x, currentTargetPoint.y, currentZ));       
            yield return null;
        }

        warningLine.enabled = false;

        GameObject projectile = Instantiate(projectilePrefab, transform.position, Quaternion.identity);
        projectile.GetComponent<Rigidbody2D>().linearVelocity = direction * bulletSpeed; 
    }
}