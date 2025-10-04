using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu()]
public class WeaponSO : ScriptableObject
{
    public string weaponName;
    public int damage;
    public string type;
    public string rusType;
    public Sprite sprite;
}
