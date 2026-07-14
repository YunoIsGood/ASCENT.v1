using UnityEngine;
using System.Collections;

public class AutoGoldItem : MonoBehaviour
{
    [Header("아이템 능력치")]
    public int goldAmount = 50;         
    public float goldInterval = 5f;    

    void Start()
    {
        StartCoroutine(GoldRoutine()); 
    }

    IEnumerator GoldRoutine()
    {
        while (true) 
        {
            yield return new WaitForSeconds(goldInterval);

            if (GameManager.Instance != null)
            {
                GameManager.Instance.AddGold(goldAmount); 
            }
        }
    }
}