using UnityEngine;
using System.Collections;

public class AutoHealItem : MonoBehaviour
{
    [Header("아이템 능력치")]
    public float healAmount = 5f;    
    public float healInterval = 3f;   

    void Start()
    {
        StartCoroutine(HealRoutine()); 
    }

    IEnumerator HealRoutine()
    {
        while (true) 
        {
            yield return new WaitForSeconds(healInterval);

            if (PlayerManager.Instance != null)
            {
                PlayerManager.Instance.Heal(healAmount);
            }
        }
    }
}