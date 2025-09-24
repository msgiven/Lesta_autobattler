using UnityEngine;

public class BarbarianFeature : IClassFeature
{
    public string ClassName => "Barbarian";

    public void OnLevelUp(Player player, Enemy enemy, int level)
    {
        if (level == 1)
        {
            if (player.moveAmount > 3)
            {
                player.IncreasDamage(2);
            }
            else
            {
                player.IncreasDamage(-1);
            }
        }
        else if (level == 2)
        {
            player.IncreasDefense(player.stamina);
        }
        else if (level == 3) {
            player.IncreasStamina(1);
        }
    }
}
