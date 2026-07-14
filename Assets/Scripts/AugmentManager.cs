using UnityEngine;

public class AugmentManager : MonoBehaviour
{
    public OrbManager orbManager;

    public void SelectDamageAugment()
    {
        orbManager.UpgradeGlobalDamage(0.2f); 
        CloseAugmentUI();
    }

    public void SelectAttackSpeedAugment()
    {
        orbManager.UpgradeGlobalAttackSpeed(0.2f); 
        CloseAugmentUI();
    }

    public void SelectOrbAugment(OrbData targetOrb)
    {
        if (targetOrb != null)
        {
            orbManager.AcquireOrUpgradeOrb(targetOrb);
        }
        CloseAugmentUI();
    }

    void CloseAugmentUI()
    {
        
    }
}