using UnityEngine;

public class SpeedUpItem : MonoBehaviour
{
    [Header("증가할 속도 수치")]
    public float speedBonus = 3f;
    public float accelBonus = 1f;

    void Start()
    {
        if (PlayerMovement.Instance != null && PlayerMovement.Instance.Data != null)
        {
            PlayerMovement.Instance.Data.runMaxSpeed += speedBonus;
            PlayerMovement.Instance.Data.runAcceleration += accelBonus;
            
            float runAccelAmount = (50 * PlayerMovement.Instance.Data.runAcceleration) / PlayerMovement.Instance.Data.runMaxSpeed;
            PlayerMovement.Instance.Data.runAccelAmount = runAccelAmount;

            Debug.Log($"[아이템] 이동 속도 증가! (현재 최대 속도: {PlayerMovement.Instance.Data.runMaxSpeed})");
        }
    }
}