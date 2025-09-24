using UnityEngine;

public interface IClassFeature 
{
    string ClassName { get; }
    void OnLevelUp(Player player, Enemy enemy, int level);
}
