using UnityEngine;
using System.Collections; 
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal; 

public class Glitch : MonoBehaviour
{
    [Header("속도 설정")]
    public float minSpeed = 2f;      
    public float maxSpeed = 15f;     
    public float acceleration = 3f;  

    [Header("거리 설정 (용암 '표면'과 플레이어 발밑 기준)")]
    public float safeDistance = 5f;  
    public float maxDistance = 25f;  

    [Header("비네트(Vignette) 설정")]
    public float vignetteStartDistance = 2.5f; 
    
    public Volume globalVolume; 
    [Range(0f, 1f)] public float maxVignetteIntensity = 0.45f; 
    [Range(0f, 1f)] public float damageVignetteIntensity = 0.6f; 
    public float pulseSpeed = 5f; 

    [Header("시작 설정")]
    public float startYOffset = -5f; 
    public float startDelay = 2f;    

    private Transform _playerTransform;
    private Collider2D _myCollider; 
    private Coroutine _damageCoroutine; 
    private bool _canMove = false; 
    private float _currentSpeed = 0f; 

    public bool isCutscenePaused = false;

    private Vignette _vignette;
    private bool _isPlayerInside = false; 

    void Start()
    {
        _myCollider = GetComponent<Collider2D>(); 

        if (globalVolume != null && globalVolume.profile.TryGet(out Vignette vignetteEffect))
        {
            _vignette = vignetteEffect;
            _vignette.intensity.overrideState = true; 
        }

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            _playerTransform = player.transform;

            if (_myCollider != null)
            {
                float extentsY = _myCollider.bounds.extents.y; 
                Vector3 startPos = transform.position;
                startPos.y = _playerTransform.position.y + startYOffset - extentsY;
                transform.position = startPos;
            }
        }

        _currentSpeed = minSpeed; 
        ResetVignette(); 
        StartCoroutine(StartDelayRoutine());
    }

    void OnDisable() { ResetVignette(); }
    void OnDestroy() { ResetVignette(); }

    public void ResetVignette()
    {
        if (_vignette != null)
        {
            _vignette.intensity.value = 0f;
        }
        _isPlayerInside = false;
    }

    IEnumerator StartDelayRoutine()
    {
        _canMove = false;
        yield return new WaitForSeconds(startDelay);
        _canMove = true;
    }

    void Update()
    {
        if (PlayerManager.Instance != null && PlayerManager.Instance.currentHealth <= 0f)
        {
            ResetVignette();
            return;
        }

        if (!_isPlayerInside)
        {
            UpdateVignetteIntensity();
        }

        if (!_canMove || isCutscenePaused) return; 
        if (GameManager.Instance != null && GameManager.Instance.isShopActive) return;

        float targetSpeed = minSpeed; 

        if (_playerTransform != null && _myCollider != null)
        {
            float glitchTopY = _myCollider.bounds.max.y;
            float distance = _playerTransform.position.y - glitchTopY;

            if (distance > safeDistance)
            {
                float t = Mathf.Clamp01((distance - safeDistance) / (maxDistance - safeDistance));
                targetSpeed = Mathf.Lerp(minSpeed, maxSpeed, t);
            }
            else if (distance < 0f)
            {
                targetSpeed = 0f; 
            }
        }

        _currentSpeed = Mathf.Lerp(_currentSpeed, targetSpeed, Time.deltaTime * acceleration);
        transform.position += Vector3.up * Time.deltaTime * _currentSpeed;
    }

    private void UpdateVignetteIntensity()
    {
        if (_vignette == null || _playerTransform == null || _myCollider == null) return;

        float glitchTopY = _myCollider.bounds.max.y;
        float distance = _playerTransform.position.y - glitchTopY;

        if (distance <= vignetteStartDistance && distance >= 0f)
        {
            float t = 1f - (distance / vignetteStartDistance); 
            _vignette.intensity.value = Mathf.Lerp(0f, maxVignetteIntensity, t);
        }
        else
        {
            _vignette.intensity.value = 0f;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (PlayerManager.Instance != null && PlayerManager.Instance.currentHealth <= 0f) return;

            _isPlayerInside = true; 
            if (_damageCoroutine != null) StopCoroutine(_damageCoroutine);
            _damageCoroutine = StartCoroutine(DamageOverTimeRoutine());
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            _isPlayerInside = false; 
            if (_damageCoroutine != null)
            {
                StopCoroutine(_damageCoroutine);
                _damageCoroutine = null;
            }
            ResetVignette();
        }
    }

    private IEnumerator DamageOverTimeRoutine()
    {
        float timer = 0f;

        while (true)
        {
            if (PlayerManager.Instance != null)
            {
                if (PlayerManager.Instance.currentHealth <= 0f)
                {
                    ResetVignette();
                    _damageCoroutine = null;
                    yield break; 
                }

                PlayerManager.Instance.TakeLavaDamage(5f); 
            }

            float damageDuration = 0.2f;
            float elapsed = 0f;

            while (elapsed < damageDuration)
            {
                if (PlayerManager.Instance != null && PlayerManager.Instance.currentHealth <= 0f)
                {
                    ResetVignette();
                    _damageCoroutine = null;
                    yield break;
                }

                elapsed += Time.deltaTime;
                timer += Time.deltaTime * pulseSpeed;

                if (_vignette != null)
                {
                    float wave = (Mathf.Sin(timer) + 1f) * 0.5f; 
                    _vignette.intensity.value = Mathf.Lerp(maxVignetteIntensity, damageVignetteIntensity, wave);
                }
                yield return null;
            }
        }
    }
}