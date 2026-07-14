using UnityEngine;

public class TutoCOin : MonoBehaviour
{
    [HideInInspector] public MapChunk myChunk; 

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("CoinEat"))
        {
            if (CoinComboManager.Instance != null)
            {
                CoinComboManager.Instance.OnEatCoin();
            }

            int currentCombo = CoinComboManager.Instance != null ? CoinComboManager.Instance.currentCombo : 0;
            float pitchValue = 1f + (currentCombo * 0.05f); 
            
            if (SoundManager.instance != null)
            {
                SoundManager.instance.PlayPitchedSFX("Coin", pitchValue);
            }

            if (GameManager.Instance != null)
            {
                GameManager.Instance.AddGold(Random.Range(10,35));
            }
            Destroy(gameObject);

        }
    }
}