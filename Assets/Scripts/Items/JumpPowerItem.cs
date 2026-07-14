using UnityEngine;

public class JumpPowerItem : MonoBehaviour
{
    [Header("증가할 점프 높이")]
    public float jumpHeightBonus = 1.5f;

    [Header("벽점프 파워 증가량")]
    public Vector2 wallJumpForceBonus = new Vector2(3f, 3f); 

    void Start()
    {
        if (PlayerMovement.Instance != null && PlayerMovement.Instance.Data != null)
        {
            PlayerData data = PlayerMovement.Instance.Data;

            data.jumpHeight += jumpHeightBonus;
            
            float gravityStrength = -(2 * data.jumpHeight) / 
                (data.jumpTimeToApex * data.jumpTimeToApex);
            
            data.jumpForce = Mathf.Abs(gravityStrength) * data.jumpTimeToApex;

            data.wallJumpForce += wallJumpForceBonus;

        }
    }
}