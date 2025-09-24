using UnityEngine;

public class BanditFeature : IClassFeature
{
    public string ClassName => "Bandit";

    public void OnLevelUp(Player player, Enemy enemy, int level)
    {
        switch (level) {
            case 1:
                if (player.agility > enemy.agility)
                {
                    player.IncreasDamage(1);
                }
                break;
            case 2:
                player.IncreaseAgility(1);
                break;
            case 3:
                player.IncreasDamage(player.moveAmount -1);
                break;
        }
    }
}
