using System.Collections;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public static PlayerMovement Instance { get; private set; }

    public PlayerData Data;

    public bool canControl = true;

    public int extraJumps = 0;     // 획득한 추가 점프 아이템 개수
    private int currentJumpsLeft;  // 공중에서 뛸 수 있는 남은 점프 횟수

    #region Variables
    public Rigidbody2D RB { get; private set; }
    private SpriteRenderer _spriteRenderer;
    private Animator _animator;

    public bool IsFacingRight { get; private set; }
    public bool IsJumping { get; private set; }
    public bool IsWallJumping { get; private set; }
    public bool isWalled { get; private set; }
    public bool IsSliding { get; private set; } // 대쉬에서 슬라이딩 상태로 변경

    public bool isKnockedBack { get; private set; }
    private float _knockbackTimer;

    public float LastOnGroundTime { get; private set; }
    public float LastOnWallTime { get; private set; }
    public float LastOnWallRightTime { get; private set; }
    public float LastOnWallLeftTime { get; private set; }

    private bool _isJumpCut;
    private bool _isJumpFalling;

    private float _wallJumpStartTime;
    private int _lastWallJumpDir;

    private float _slideStartTime; // 슬라이딩 시작 시간
    private float _slideCooldownTimer; // 슬라이딩 쿨다운 타이머
    private Vector2 _slideDirection; // 슬라이딩 방향

    private Vector2 _moveInput;
    public float LastPressedJumpTime { get; private set; }

    private bool _isTouchingWall;

    [Header("Checks")] 
    [SerializeField] private Transform _groundCheckPoint;
    [SerializeField] private Vector2 _groundCheckSize = new Vector2(0.49f, 0.03f);
    [Space(5)]
    [SerializeField] private Transform _frontWallCheckPoint;
    [SerializeField] private Transform _backWallCheckPoint;
    [SerializeField] private Vector2 _wallCheckSize = new Vector2(0.5f, 1f);

    [Header("Layers & Tags")]
    [SerializeField] private LayerMask _groundLayer;

    [SerializeField] private BoxCollider2D _boundaryCollider;
    private Vector2 _playerExtents;

    private const float VELOCITY_THRESHOLD = 0.01f;
    private const float ZERO_THRESHOLD = 0.001f;
    #endregion

    private void Awake()
    {
        if (Data != null) 
        {
            Data = Instantiate(Data);
        }

        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        RB = GetComponent<Rigidbody2D>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _animator = GetComponent<Animator>();

        Collider2D myCollider = GetComponent<Collider2D>();
        if (myCollider != null)
        {
            _playerExtents = myCollider.bounds.extents;
        }
    }

    private void Start()
    {
        SetGravityScale(Data.gravityScale);
        IsFacingRight = true;
    }

    private void LateUpdate()
    {
        if (_boundaryCollider != null)
        {
            Vector3 pos = transform.position;
            Bounds bounds = _boundaryCollider.bounds;

            pos.x = Mathf.Clamp(pos.x, bounds.min.x + _playerExtents.x, bounds.max.x - _playerExtents.x);
            pos.y = Mathf.Clamp(pos.y, bounds.min.y + _playerExtents.y, bounds.max.y - _playerExtents.y);

            transform.position = pos;
        }
    }

    private void Update()
    {
        #region TIMERS
        LastOnGroundTime -= Time.deltaTime;
        LastOnWallTime -= Time.deltaTime;
        LastOnWallRightTime -= Time.deltaTime;
        LastOnWallLeftTime -= Time.deltaTime;
        LastPressedJumpTime -= Time.deltaTime;
        _slideCooldownTimer -= Time.deltaTime; 

        if (isKnockedBack)
        {
            _knockbackTimer -= Time.deltaTime;
            if (_knockbackTimer <= 0)
            {
                isKnockedBack = false;
            }
        }

        if (IsSliding && Time.time - _slideStartTime > Data.dashDuration)
        {
            StopGroundedSlide();
        }
        #endregion

        #region INPUT HANDLER
    if (canControl && !isKnockedBack && !IsSliding) 
    {
        _moveInput.x = Input.GetAxisRaw("Horizontal");
        _moveInput.y = Input.GetAxisRaw("Vertical");

        if (_moveInput.x != 0)
            CheckDirectionToFace(_moveInput.x > 0);

        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.C) || Input.GetKeyDown(KeyCode.J))
        {
            OnJumpInput();
        }

        if (Input.GetKeyUp(KeyCode.Space) || Input.GetKeyUp(KeyCode.C) || Input.GetKeyUp(KeyCode.J))
        {
            OnJumpUpInput();
        }

        if ((Input.GetKeyDown(KeyCode.LeftShift) || Input.GetKeyDown(KeyCode.RightShift)) && CanSlideGround())
        {
            StartGroundedSlide();
        }
    }
    else if (!canControl || isKnockedBack)
    {
        _moveInput = Vector2.zero;
    }
    #endregion

        #region COLLISION CHECKS
        if (!IsJumping)
        {
            if (Physics2D.OverlapBox(_groundCheckPoint.position, _groundCheckSize, 0, _groundLayer))
            {
                LastOnGroundTime = Data.coyoteTime;
                
                currentJumpsLeft = extraJumps; 
            }
        }

        if (!IsWallJumping)
        {
            bool isFrontWall = Physics2D.OverlapBox(_frontWallCheckPoint.position, _wallCheckSize, 0, _groundLayer);
            bool isBackWall = Physics2D.OverlapBox(_backWallCheckPoint.position, _wallCheckSize, 0, _groundLayer);

            if ((isFrontWall && IsFacingRight) || (isBackWall && !IsFacingRight))
                LastOnWallRightTime = Data.coyoteTime;

            if ((isFrontWall && !IsFacingRight) || (isBackWall && IsFacingRight))
                LastOnWallLeftTime = Data.coyoteTime;

            LastOnWallTime = Mathf.Max(LastOnWallLeftTime, LastOnWallRightTime);
            _isTouchingWall = isFrontWall || isBackWall;
        }

        UpdateAnimator();
        #endregion
        #region JUMP CHECKS
        if (IsJumping && RB.linearVelocity.y < 0)
        {
            IsJumping = false;
            if(!IsWallJumping) _isJumpFalling = true;
        }

        if (IsWallJumping && Time.time - _wallJumpStartTime > Data.wallJumpTime)
        {
            IsWallJumping = false;
        }

        if (LastOnGroundTime > 0 && !IsJumping && !IsWallJumping)
        {
            _isJumpCut = false;
            _isJumpFalling = false;
        }

        if (!isKnockedBack && !IsSliding) 
        {
            if (CanWallJump() && LastPressedJumpTime > 0)
            {
                IsWallJumping = true;
                IsJumping = false;
                _isJumpCut = false;
                _isJumpFalling = false;
                _wallJumpStartTime = Time.time;
                _lastWallJumpDir = (LastOnWallRightTime > 0) ? -1 : 1;
                WallJump(_lastWallJumpDir);
            }
            else if (CanJump() && LastPressedJumpTime > 0)
            {
                IsJumping = true;
                IsWallJumping = false;
                _isJumpCut = false;
                _isJumpFalling = false;
                Jump();
            }
        }
        #endregion

        #region SLIDE CHECKS (Wall Slide)
        if (LastOnWallTime > 0 && LastOnGroundTime <= 0 && !isKnockedBack && !IsSliding) // 슬라이딩 중에는 벽 슬라이드 불가 
        {
            isWalled = true;
            IsJumping = false; 
        }
        else
        {
            isWalled = false;
        }
        #endregion

        #region GRAVITY
        UpdateGravity();
        #endregion
    }

    private void FixedUpdate()
    {
        if (isKnockedBack) return;

        if (IsSliding)
        {
            ExecuteGroundedSlide();
            return;
        }

        Run(IsWallJumping ? Data.wallJumpRunLerp : 1);

        if (isWalled)
            Slide();
    }

    private void UpdateAnimator()
    {
        _animator.SetFloat("Speed", Mathf.Abs(RB.linearVelocity.x));
        _animator.SetFloat("yVelocity", RB.linearVelocity.y);
        _animator.SetBool("isGrounded", LastOnGroundTime > 0);
        _animator.SetBool("isWalled", isWalled);
        _animator.SetBool("IsSlide", IsSliding); 
        
        _spriteRenderer.flipX = isWalled;
    }

    private void UpdateGravity()
    {
        if (IsSliding || isWalled)
        {
            SetGravityScale(0);
        }
        else if (_isJumpCut)
        {
            ApplyJumpCutGravity();
        }
        else if ((IsJumping || IsWallJumping || _isJumpFalling) && Mathf.Abs(RB.linearVelocity.y) < Data.jumpHangTimeThreshold)
        {
            SetGravityScale(Data.gravityScale * Data.jumpHangGravityMult);
        }
        else if (RB.linearVelocity.y < 0)
        {
            ApplyFallGravity();
        }
        else
        {
            SetGravityScale(Data.gravityScale);
        }
    }

    private void ApplyJumpCutGravity()
    {
        SetGravityScale(Data.gravityScale * Data.jumpCutGravityMult);
        RB.linearVelocity = new Vector2(RB.linearVelocity.x, Mathf.Max(RB.linearVelocity.y, -Data.maxFallSpeed));
    }

    private void ApplyFallGravity()
    {
        SetGravityScale(Data.gravityScale * Data.fallGravityMult);
        RB.linearVelocity = new Vector2(RB.linearVelocity.x, Mathf.Max(RB.linearVelocity.y, -Data.maxFallSpeed));
    }

    public void ApplyKnockback(Vector2 direction, float force, float duration = 0.2f)
    {
        isKnockedBack = true;
        _knockbackTimer = duration;

        isWalled = false;
        IsJumping = false;
        IsWallJumping = false;
        IsSliding = false; 
        
        RB.linearVelocity = Vector2.zero;

        RB.AddForce(direction.normalized * force, ForceMode2D.Impulse);
    }

    #region INPUT CALLBACKS
    public void OnJumpInput()
    {
        LastPressedJumpTime = Data.jumpInputBufferTime;
    }

    public void OnJumpUpInput()
    {
        if (CanJumpCut() || CanWallJumpCut())
            _isJumpCut = true;
    }
    #endregion

    #region GENERAL METHODS
    public void SetGravityScale(float scale)
    {
        RB.gravityScale = scale;
    }
    #endregion

    #region GROUNDED SLIDE METHODS
    private bool CanSlideGround()
    {
        return !IsSliding && _slideCooldownTimer <= 0 && !isKnockedBack && LastOnGroundTime > 0;
    }

    private void StartGroundedSlide()
    {
        IsSliding = true;
        _slideStartTime = Time.time;
        _slideCooldownTimer = Data.dashCooldown;

        RB.linearVelocity = Vector2.zero;

        if (_moveInput.x != 0)
        {
            _slideDirection = new Vector2(Mathf.Sign(_moveInput.x), 0);
        }
        else
        {
            _slideDirection = IsFacingRight ? Vector2.right : Vector2.left;
        }

        IsJumping = false;
        IsWallJumping = false;
        _isJumpCut = false;
    }

    private void ExecuteGroundedSlide()
    {
        RB.linearVelocity = _slideDirection * Data.dashSpeed;
    }

    private void StopGroundedSlide()
    {
        IsSliding = false;
    }
    #endregion

    #region RUN METHODS
    private void Run(float lerpAmount)
    {
        float targetSpeed = _moveInput.x * Data.runMaxSpeed;
        targetSpeed = Mathf.Lerp(RB.linearVelocity.x, targetSpeed, lerpAmount);

        float accelRate = GetAccelerationRate(targetSpeed);
        
        if (IsInJumpHang())
        {
            accelRate *= Data.jumpHangAccelerationMult;
            targetSpeed *= Data.jumpHangMaxSpeedMult;
        }

        if (ShouldConserveMomentum(targetSpeed))
        {
            accelRate = 0; 
        }

        float speedDif = targetSpeed - RB.linearVelocity.x;
        float movement = speedDif * accelRate;

        RB.AddForce(movement * Vector2.right, ForceMode2D.Force);
    }

    private float GetAccelerationRate(float targetSpeed)
    {
        bool isMoving = Mathf.Abs(targetSpeed) > VELOCITY_THRESHOLD;
        
        if (LastOnGroundTime > 0)
            return isMoving ? Data.runAccelAmount : Data.runDeccelAmount;
        else
            return isMoving ? Data.runAccelAmount * Data.accelInAir : Data.runDeccelAmount * Data.deccelInAir;
    }

    private bool IsInJumpHang()
    {
        return (IsJumping || IsWallJumping || _isJumpFalling) && Mathf.Abs(RB.linearVelocity.y) < Data.jumpHangTimeThreshold;
    }

    private bool ShouldConserveMomentum(float targetSpeed)
    {
        if (!Data.doConserveMomentum || Mathf.Abs(targetSpeed) <= VELOCITY_THRESHOLD || LastOnGroundTime >= 0)
            return false;

        return Mathf.Abs(RB.linearVelocity.x) > Mathf.Abs(targetSpeed) && 
               Mathf.Sign(RB.linearVelocity.x) == Mathf.Sign(targetSpeed);
    }

    private void Turn()
    {
        transform.localScale = new Vector3(-transform.localScale.x, transform.localScale.y, transform.localScale.z);
        IsFacingRight = !IsFacingRight;
    }
    #endregion

    #region JUMP METHODS
    private void Jump()
    {
        if (LastOnGroundTime <= 0)
        {
            currentJumpsLeft--;
        }

        LastPressedJumpTime = 0;
        LastOnGroundTime = 0;

        RB.linearVelocity = new Vector2(RB.linearVelocity.x, 0);

        float force = Data.jumpForce;
        RB.AddForce(Vector2.up * force, ForceMode2D.Impulse);
        SoundManager.instance.PlaySFX("Jump");
    }
    

    private void WallJump(int dir)
    {
        LastPressedJumpTime = 0;
        LastOnGroundTime = 0;
        LastOnWallRightTime = 0;
        LastOnWallLeftTime = 0;
        LastOnWallTime = 0;

        RB.linearVelocity = new Vector2(RB.linearVelocity.x, 0);

        Vector2 force = new Vector2(Data.wallJumpForce.x, Data.wallJumpForce.y);
        force.x *= dir; 

        if (Mathf.Sign(RB.linearVelocity.x) != Mathf.Sign(force.x))
            force.x -= RB.linearVelocity.x;

        RB.AddForce(force, ForceMode2D.Impulse);
        SoundManager.instance.PlaySFX("Jump");
    }
    #endregion

    #region OTHER MOVEMENT METHODS (Wall Slide)
    private void Slide()
    {
        float speedDif = Data.slideSpeed - RB.linearVelocity.y; 
        float movement = speedDif * Data.slideAccel;
        float maxMovement = Mathf.Abs(speedDif) / Time.fixedDeltaTime;
        movement = Mathf.Clamp(movement, -maxMovement, maxMovement);

        RB.AddForce(movement * Vector2.up);
    }
    #endregion

    #region CHECK METHODS
    public void CheckDirectionToFace(bool isMovingRight)
    {
        if (isMovingRight != IsFacingRight)
            Turn();
    }
    private bool CanJump()
    {
        return (LastOnGroundTime > 0 && !IsJumping) || currentJumpsLeft > 0;
    }

    private bool CanWallJump()
    {
        return LastPressedJumpTime > 0 && LastOnWallTime > 0 && LastOnGroundTime <= 0 && (!IsWallJumping ||
             (LastOnWallRightTime > 0 && _lastWallJumpDir == 1) || (LastOnWallLeftTime > 0 && _lastWallJumpDir == -1));
    }

    private bool CanJumpCut()
    {
        return IsJumping && RB.linearVelocity.y > 0;
    }

    private bool CanWallJumpCut()
    {
        return IsWallJumping && RB.linearVelocity.y > 0;
    }

    public bool CanSlide()
    {
        return LastOnWallTime > 0 && LastOnGroundTime <= 0 && !IsSliding;
    }
    #endregion

    #region EDITOR METHODS
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(_groundCheckPoint.position, _groundCheckSize);
        Gizmos.color = Color.blue;
        Gizmos.DrawWireCube(_frontWallCheckPoint.position, _wallCheckSize);
        Gizmos.color = Color.red;
    }
    #endregion

    public void SetControl(bool state)
    {
        canControl = state;
        if (!state)
        {
            _moveInput = Vector2.zero;
            RB.linearVelocity = new Vector2(0, RB.linearVelocity.y); 
            IsSliding = false;
        }
    }
}