using UnityEngine;

public class WarriorFeature : IClassFeature
{
    public string ClassName => "Warrior";

    public void OnLevelUp(Player player, Enemy enemy, int level)
    {
        switch (level) {
            case 1:
                player.IncreaseWeaponDamage(player.initialWeaponDamage);
                break;
            case 2:
                if (player.damage > enemy.strength)
                {
                    player.IncreasDefense(3);
                }
                break;
            case 3:
                player.IncreasDamage(1);
                break;
        }
    }
}
