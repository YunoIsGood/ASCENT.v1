using UnityEngine;
using TMPro; 
using DG.Tweening; 
using System.Collections; 

public class CoinComboManager : MonoBehaviour
{
    public static CoinComboManager Instance; 

    [Header("--- Combo Settings ---")]
    public int currentCombo = 0;
    public int maxComboStack = 10;       
    public float comboDuration = 1.5f;   
    private float comboTimer = 0f;
    private bool isComboActive = false;

    [Header("--- Exp Balancing ---")]
    public float baseExpPerCoin = 10f; 

    [Header("--- 3D/2D Text Prefab ---")]
    public GameObject comboTextPrefab; 
    public Transform playerTransform;   

    void Awake()
    {
        Instance = this;
    }

    void Update()
    {
        if (isComboActive)
        {
            comboTimer -= Time.deltaTime;
            if (comboTimer <= 0)
            {
                ResetCombo(); 
            }
        }
    }

    public void OnEatCoin()
    {
        if (currentCombo < maxComboStack)
        {
            currentCombo++;
            
            if (currentCombo == maxComboStack)
            {
                if (PlayerManager.Instance != null)
                {
                    PlayerManager.Instance.StartComboRainbowMode(comboDuration);
                }
            }
        }

        if (currentCombo == maxComboStack && PlayerManager.Instance != null)
        {
            PlayerManager.Instance.StartComboRainbowMode(comboDuration);
        }

        comboTimer = comboDuration; 
        isComboActive = true;

        SpawnComboText();

        float bonusExp = baseExpPerCoin + (currentCombo * 1.35f);
        if (LevelManager.Instance != null)
        {
            LevelManager.Instance.AddExp(bonusExp);
        }
    }

    private void SpawnComboText()
    {
        if (comboTextPrefab == null || playerTransform == null) return;

        Vector3 spawnPos = playerTransform.position + new Vector3(0, 1.2f, 0);
        GameObject textObj = Instantiate(comboTextPrefab, spawnPos, Quaternion.identity);

        TextMeshPro tmp = textObj.GetComponent<TextMeshPro>();
        if (tmp != null)
        {
            if (currentCombo >= maxComboStack)
            {
                tmp.text = "MAX STACK!";
                tmp.color = Color.yellow; 
            }
            else
            {
                tmp.text = $"{currentCombo} COMBO!";
            }
            
            float sizeMultiplier = Mathf.Min(1f + (currentCombo * 0.04f), 1.4f);
            textObj.transform.localScale = Vector3.one * sizeMultiplier;
        }

        float baseJumpPower = 0.5f;
        float comboBonusHeight = currentCombo * 0.08f; 
        float finalJumpPower = Mathf.Min(baseJumpPower + comboBonusHeight, 1.5f);

        float randomX = Random.Range(-0.4f, 0.4f);
        Vector3 targetPos = spawnPos + new Vector3(randomX, finalJumpPower * 0.5f, 0);

        float randomZAngle = Random.Range(-12f, 12f);
        textObj.transform.DORotate(new Vector3(0, 0, randomZAngle), 0.4f);

        textObj.transform.DOJump(targetPos, finalJumpPower, 1, 0.4f)
            .SetEase(Ease.OutQuad)
            .SetUpdate(true); 

        Sequence fadeSequence = DOTween.Sequence().SetUpdate(true);
        fadeSequence.AppendInterval(0.2f); 
        fadeSequence.Append(tmp.DOFade(0, 0.15f)); 
        fadeSequence.OnComplete(() => Destroy(textObj)); 
    }

    private void ResetCombo()
    {
        currentCombo = 0;
        comboTimer = 0f;
        isComboActive = false;

        if (PlayerManager.Instance != null)
        {
            PlayerManager.Instance.StopComboRainbowMode();
        }

        Debug.Log("콤보 타임아웃! 콤보수가 초기화되었습니다.");
    }
}