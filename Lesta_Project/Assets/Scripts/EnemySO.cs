using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu()]
public class EnemySO : ScriptableObject
{
    public string enName;
    public string rusName;
    public AnimatorOverrideController animator;
    public int health;
    public int weaponDamage;
    public int strength;
    public int agility;
    public int stamina;
    public WeaponSO weapon;
    public string feature;
    public Sprite sprite;
    
}
