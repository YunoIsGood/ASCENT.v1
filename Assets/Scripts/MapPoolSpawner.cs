using UnityEngine;
using System.Collections.Generic;

public class MapPoolManager : MonoBehaviour
{
    [Header("설정")]
    public GameObject[] mapPrefabs; 
    public GameObject[] shopPrefabs;  
    public float chunkHeight = 20f;    
    public float startYPosition = -10f; 

    [Header("상점 주기")]
    public int shopInterval = 5;        

    [Header("플레이어")]
    public Transform playerTransform;  
    public float spawnAheadDistance = 25f; 

    public int initialSpawnCount = 5;

    private List<GameObject> _mapPool = new List<GameObject>();       
    private List<GameObject> _shopPool = new List<GameObject>(); 
    private Queue<GameObject> _activeChunks = new Queue<GameObject>(); 
    
    private float _lastSpawnY = 0f;    
    private int _normalChunkCount = 0;   

    void Start()
{
    if (mapPrefabs == null || mapPrefabs.Length == 0 || shopPrefabs == null || shopPrefabs.Length == 0)
    {
        Debug.LogError("맵,상점 프리팹 없음");
        return;
    }

    _lastSpawnY = startYPosition;

    int targetPoolSize = Mathf.Max(initialSpawnCount + 2, mapPrefabs.Length * 2);

    for (int i = 0; i < targetPoolSize; i++)
    {
        int prefabIndex = i % mapPrefabs.Length; 
        GameObject chunk = Instantiate(mapPrefabs[prefabIndex], Vector3.zero, Quaternion.identity);
        chunk.SetActive(false);
        _mapPool.Add(chunk);
    }

    for (int i = 0; i < shopPrefabs.Length * 2; i++)
    {
        int shopIndex = i % shopPrefabs.Length;
        GameObject shop = Instantiate(shopPrefabs[shopIndex], Vector3.zero, Quaternion.identity);
        shop.SetActive(false);
        _shopPool.Add(shop);
    }

    for (int i = 0; i < initialSpawnCount; i++)
    {
        ActivateNextChunk();
    }
}

    void Update()
    {
        if (playerTransform == null) return;

        while (_lastSpawnY - playerTransform.position.y < spawnAheadDistance)
        {
            ActivateNextChunk(); 
            RecycleBottomChunkToPool();       
        }
    }

    void ActivateNextChunk()
    {
        GameObject selectedChunk = null;

        if (_normalChunkCount >= shopInterval)
        {
            selectedChunk = GetInactiveChunkFromPool(_shopPool);
            
            if (selectedChunk != null)
            {
                _normalChunkCount = 0; 
            }
        }
        
        if (selectedChunk == null)
        {
            selectedChunk = GetInactiveChunkFromPool(_mapPool);
            if (selectedChunk != null)
            {
                _normalChunkCount++; 
            }
        }

        if (selectedChunk != null)
        {
            selectedChunk.transform.position = new Vector3(0f, _lastSpawnY, 0f);
            selectedChunk.SetActive(true); 

            _activeChunks.Enqueue(selectedChunk);
            _lastSpawnY += chunkHeight;
        }
        else
        {
            Debug.LogWarning("사용할 수 있는 맵 부족");
        }
    }

    GameObject GetInactiveChunkFromPool(List<GameObject> pool)
    {
        List<int> availableIndices = new List<int>();
        for (int i = 0; i < pool.Count; i++)
        {
            if (!pool[i].activeSelf)
            {
                availableIndices.Add(i);
            }
        }

        if (availableIndices.Count == 0) return null;

        int randomIndex = availableIndices[Random.Range(0, availableIndices.Count)];
        return pool[randomIndex];
    }

    public void RecycleBottomChunkToPool()
    {
        if (_activeChunks.Count == 0) return;

        GameObject bottomChunk = _activeChunks.Dequeue();
        bottomChunk.SetActive(false);
    }
}