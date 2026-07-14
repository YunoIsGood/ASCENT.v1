using UnityEngine;
using TMPro; 
using DG.Tweening; 

public class DamageText : MonoBehaviour
{
    private TMP_Text textMesh;

    [Header("연출 설정")]
    public float floatDistance = 1.5f;
    public float duration = 0.8f;      
    public float randomSpread = 0.7f;  

    void Awake()
    {
        textMesh = GetComponent<TMP_Text>();
    }

    public void Setup(float damageAmount)
    {
        textMesh.text = damageAmount.ToString("F0"); 

        float randomX = Random.Range(-randomSpread, randomSpread);
        float randomY = Random.Range(-randomSpread, randomSpread);
        transform.position += new Vector3(randomX, randomY, 0f);

        transform.localScale = Vector3.one;

        transform.DOMoveY(transform.position.y + floatDistance, duration).SetEase(Ease.OutQuart);
        DOTween.To(() => textMesh.alpha, x => textMesh.alpha = x, 0f, duration * 0.5f)
               .SetDelay(duration * 0.5f)
               .OnComplete(() => Destroy(gameObject));
    }
}