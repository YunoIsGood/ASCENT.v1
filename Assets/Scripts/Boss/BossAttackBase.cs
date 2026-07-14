using UnityEngine;
using System.Collections;

public abstract class BossAttackBase : MonoBehaviour
{
    public abstract IEnumerator ExecuteAttack();
}