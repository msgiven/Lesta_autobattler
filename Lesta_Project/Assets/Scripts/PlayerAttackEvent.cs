using UnityEngine;

public class PlayerAttackEvent : MonoBehaviour
{
    public void InflictDamage()
    {
        GameManager.Instance.PlayerInflictDamage();
    }
}
