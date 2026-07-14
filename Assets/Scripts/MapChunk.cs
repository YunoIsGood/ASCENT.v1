using UnityEngine;
using System.Collections.Generic;

public class MapChunk : MonoBehaviour
{
    public Transform[] coinPositions;
    private List<GameObject> _spawnedCoins = new List<GameObject>();

    private void OnEnable()
    {
        if (CoinPoolManager.Instance == null || coinPositions == null) return;

        foreach (Transform pos in coinPositions)
        {
            GameObject coin = CoinPoolManager.Instance.GetCoin(pos.position);
            _spawnedCoins.Add(coin);
            
            Coin coinScript = coin.GetComponent<Coin>();
            if (coinScript != null)
            {
                coinScript.myChunk = this;
            }
        }
    }

    public void RemoveCoinFromList(GameObject coin)
    {
        if (_spawnedCoins.Contains(coin))
        {
            _spawnedCoins.Remove(coin);
        }
    }

    private void OnDisable()
    {
        if (CoinPoolManager.Instance == null) return;
        
        foreach (GameObject coin in _spawnedCoins)
        {
            if (coin != null && coin.activeSelf)
            {
                CoinPoolManager.Instance.ReturnCoin(coin);
            }
        }
        _spawnedCoins.Clear();
    }
}