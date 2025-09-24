using UnityEngine;

[CreateAssetMenu()]
public class EnemySO : ScriptableObject
{
    public string enName;
    public AnimatorOverrideController animator;
    public int health;
    public int weaponDamage;
    public int strength;
    public int agility;
    public int stamina;
    public WeaponSO weapon;
    
}
