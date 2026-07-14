using UnityEngine;

public class CoinEatRangeItem : MonoBehaviour
{
    [Header("자석 범위 설정")]
    public float rangeMultiplier = 1.5f;

    void Start()
    {
        GameObject coinEatObj = GameObject.FindWithTag("CoinEat");

        if (coinEatObj != null)
        {
            CapsuleCollider2D coinCollider = coinEatObj.GetComponent<CapsuleCollider2D>();
            if (coinCollider != null)
            {
                coinCollider.size *= rangeMultiplier;
                
                Debug.Log($"{rangeMultiplier}배 늘어남 (새로운 Size: {coinCollider.size})");
            }
            else
            {
                Debug.LogError("'CoinEat' 오브젝트에서 CapsuleCollider2D를 찾을 수 없습니다");
            }
        }
        else
        {
            Debug.LogError("'CoinEat' 태그를 가진 오브젝트를 찾을 수 없습니다");
        }
    }
}