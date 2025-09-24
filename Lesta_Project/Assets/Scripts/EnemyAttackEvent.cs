using UnityEngine;

public class EnemyAttackEvent : MonoBehaviour
{
    public void InflictDamage()
    {
        GameManager.Instance.EnemyInflictDamage();
    }
}
