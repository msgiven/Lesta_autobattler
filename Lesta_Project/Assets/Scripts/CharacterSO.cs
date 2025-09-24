using UnityEngine;

[CreateAssetMenu()]
public class CharacterSO : ScriptableObject
{
    public string characterName;
    public int health;
    public WeaponSO weapon;
}
