using UnityEngine;
using System.Collections.Generic;

public class CoinPoolManager : MonoBehaviour
{
    public static CoinPoolManager Instance;

    [Header("코인 설정")]
    public GameObject coinPrefab;
    public int poolSize = 200; // 화면에 동시에 존재할 수 있는 최대 코인 수

    private Queue<GameObject> _coinPool = new Queue<GameObject>();

    void Awake()
    {
        Instance = this;
        InitializePool();
    }
    //풀 만들기
    void InitializePool()
    {
        for (int i = 0; i < poolSize; i++)
        {
            GameObject coin = Instantiate(coinPrefab, Vector3.zero, Quaternion.identity, transform);
            coin.SetActive(false);
            _coinPool.Enqueue(coin);
        }
    }

    // 풀에서 코인 꺼내기
    public GameObject GetCoin(Vector3 position)
    {
        if (_coinPool.Count > 0)
        {
            GameObject coin = _coinPool.Dequeue();
            coin.transform.position = position;
            coin.SetActive(true);
            return coin;
        }
        else
        {
            // 풀이 모자라면 하나 더 생성해서 주기
            GameObject coin = Instantiate(coinPrefab, position, Quaternion.identity, transform);
            return coin;
        }
    }

    // 먹었거나 화면 밖으로 사라진 코인 반납하기
    public void ReturnCoin(GameObject coin)
    {
        coin.SetActive(false);
        _coinPool.Enqueue(coin);
    }
}