using System.Collections.Generic;
using UnityEngine;

public class OrbManager : MonoBehaviour
{
    [Header("Orb Data Pool")]
    public List<OrbData> allOrbTypes; 

    [Header("플레이어 추적")]
    public Transform playerTransform; 

    [Header("Global Upgrade Stats")]
    public float globalDamageLevel = 1f;      
    public float globalAttackSpeedLevel = 1f; 
    public float rotationSpeed = 60f;         

    [HideInInspector] public List<OrbController> ownedOrbs = new List<OrbController>();
    private float currentAngleOffset = 0f;

    void Update()
    {
        if (playerTransform != null)
        {
            transform.position = playerTransform.position;
        }

        currentAngleOffset += rotationSpeed * Time.deltaTime;
        PositionOrbs();
    }

    public List<OrbController> GetOwnedOrbsOfData(OrbData targetData)
    {
        List<OrbController> found = new List<OrbController>();
        foreach (var orb in ownedOrbs)
        {
            if (orb.data == targetData)
                found.Add(orb);
        }
        return found;
    }

    public void AcquireOrUpgradeOrb(OrbData selectedOrbData)
    {
        OrbController upgradeTarget = null;
        
        foreach (var orb in ownedOrbs)
        {
            if (orb.data == selectedOrbData && orb.currentLevel < 3)
            {
                upgradeTarget = orb;
                break; 
            }
        }

        if (upgradeTarget != null)
        {
            upgradeTarget.LevelUp();
        }
        else
        {
            GameObject newOrbObj = new GameObject($"{selectedOrbData.orbName}_Instance");
            newOrbObj.transform.SetParent(this.transform);

            OrbController controller = newOrbObj.AddComponent<OrbController>();
            controller.Initialize(selectedOrbData);
            controller.UpdateGlobalModifiers(globalDamageLevel, globalAttackSpeedLevel);

            ownedOrbs.Add(controller); 
        }
    }

    public void UpgradeGlobalDamage(float amount)
    {
        globalDamageLevel += amount;
        NotifyStats();
    }

    public void UpgradeGlobalAttackSpeed(float amount)
    {
        globalAttackSpeedLevel += amount;
        NotifyStats();
    }

    void NotifyStats()
    {
        foreach (var orb in ownedOrbs)
        {
            orb.UpdateGlobalModifiers(globalDamageLevel, globalAttackSpeedLevel);
        }
    }

    void PositionOrbs()
    {
        int count = ownedOrbs.Count;
        if (count == 0) return;

        int index = 0;
        foreach (var orb in ownedOrbs)
        {
            float angle = (index * (360f / count)) + currentAngleOffset;
            float radian = angle * Mathf.Deg2Rad;

            float x = Mathf.Cos(radian) * orb.data.orbitRadius;
            float y = Mathf.Sin(radian) * orb.data.orbitRadius;

            orb.transform.localPosition = new Vector3(x, y, 0f);
            index++;
        }
    }
}