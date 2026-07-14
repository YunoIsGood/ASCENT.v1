using UnityEngine;

public class DoubleJumpItem : MonoBehaviour
{
    [Header("추가할 점프 횟수")]
    public int extraJumpCount = 1; 

    void Start()
    {
        if (PlayerMovement.Instance != null)
        {
            PlayerMovement.Instance.extraJumps += extraJumpCount;
        }
    }
}