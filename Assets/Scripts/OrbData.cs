using UnityEngine;

[CreateAssetMenu(fileName = "NewOrbData", menuName = "OrbSystem/OrbData")]
public class OrbData : ScriptableObject
{
    [Header("UI Info")]
    public Sprite orbIcon; // UI 버튼에 보여줄 구체 아이콘 이미지
    public string orbName; // 구체 이름 (Fire, Water 등)
    
    [TextArea(2, 3)] 
    public string orbDescription; 

    [Header("Prefabs")]
    public GameObject orbPrefab;        // 구체 자체의 그래픽 프리팹
    public GameObject projectilePrefab; // 보스에게 발사할 투사체 프리팹
    
    [Header("Base Stats")]
    public float baseDamage = 10f;       // 기본 데미지
    public float baseAttackSpeed = 2f;   // 기본 공격 주기 (초 단위, 낮을수록 빠름)
    public float orbitRadius = 2f;       // 플레이어로부터 떨어질 거리
    
    public Color orbColor = Color.white;
}