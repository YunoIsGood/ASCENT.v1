using UnityEngine;

[CreateAssetMenu(menuName = "Player Data")] 
public class PlayerData : ScriptableObject
{
    [Header("중력 (Gravity)")]
    [HideInInspector] public float gravityStrength; 
    [HideInInspector] public float gravityScale; 
                                                 
    [Space(5)]
    public float fallGravityMult; 
    public float maxFallSpeed; 
    [Space(5)]
    public float fastFallGravityMult; 
                                      
    public float maxFastFallSpeed; 
    
    [Space(20)]

    [Header("달리기 (Run)")]
    public float runMaxSpeed; 
    public float runAcceleration; 
    [HideInInspector] public float runAccelAmount; 
    public float runDecceleration; 
    [HideInInspector] public float runDeccelAmount; 
    [Space(5)]
    [Range(0f, 1)] public float accelInAir; 
    [Range(0f, 1)] public float deccelInAir; 
    [Space(5)]
    public bool doConserveMomentum = true; 

    [Space(20)]

    [Header("점프 (Jump)")]
    public float jumpHeight; 
    public float jumpTimeToApex; 
    [HideInInspector] public float jumpForce; 

    [Header("점프 공통 (Both Jumps)")]
    public float jumpCutGravityMult; 
    [Range(0f, 1)] public float jumpHangGravityMult; 
    public float jumpHangTimeThreshold; 
    [Space(0.5f)]
    public float jumpHangAccelerationMult; 
    public float jumpHangMaxSpeedMult; 

    [Header("벽 점프 (Wall Jump)")]
    public Vector2 wallJumpForce; 
    [Space(5)]
    [Range(0f, 1f)] public float wallJumpRunLerp; 
    [Range(0f, 1.5f)] public float wallJumpTime; 
    public bool doTurnOnWallJump; 

    [Space(20)]

    [Header("슬라이딩 (Slide)")]
    public float slideSpeed; 
    public float slideAccel; 

    [Space(20)]

    [Header("대쉬 (Dash)")]
    public float dashSpeed = 20f; // 대쉬 속도
    public float dashDuration = 0.2f; // 대쉬 지속 시간
    public float dashCooldown = 1f; // 대쉬 쿨다운 (다시 대쉬할 수 있을 때까지의 시간)

    [Space(20)]

    [Header("보정 (Assists)")]
    [Range(0.01f, 0.5f)] public float coyoteTime; 
    [Range(0.01f, 0.5f)] public float jumpInputBufferTime; 
    

    private void OnValidate()
    {
        gravityStrength = -(2 * jumpHeight) / (jumpTimeToApex * jumpTimeToApex);
        gravityScale = gravityStrength / Physics2D.gravity.y;

        runAccelAmount = (50 * runAcceleration) / runMaxSpeed;
        runDeccelAmount = (50 * runDecceleration) / runMaxSpeed;

        jumpForce = Mathf.Abs(gravityStrength) * jumpTimeToApex;

        #region 변수 범위 제한
        runAcceleration = Mathf.Clamp(runAcceleration, 0.01f, runMaxSpeed);
        runDecceleration = Mathf.Clamp(runDecceleration, 0.01f, runMaxSpeed);
        #endregion
    }
}