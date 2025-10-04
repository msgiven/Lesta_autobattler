using UnityEngine;

public class Entity : MonoBehaviour
{
    public Animator animator { get; protected set; }
    public int health { get; protected set; }
    public int agility { get; protected set; }
    public int damage { get; protected set; }
    public int weaponDamage { get; protected set; }
    public int stamina { get; protected set; }

    public WeaponSO weaponSO { get; protected set; }
    public StateMachine stateMachine{  get; protected set; }
    protected virtual void Awake()
    {
        stateMachine = new StateMachine();
    }
}
