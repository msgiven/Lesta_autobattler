using UnityEngine;

public class BarbarianFeature : IClassFeature
{
    public string ClassName => "Barbarian";

    public void OnLevelUp(Player player, Enemy enemy, int level)
    {
        switch (level)
        {
            case 1:
                if (GameManager.Instance.playerMovementAmount < 3)
                {
                    player.ChangeDamage(2);
                }
                else
                {
                    player.ChangeDamage(-1);
                }
                break;
            case 2:
                player.ChangeDefense(player.stamina);
                break;
            case 3:
                player.ChangeStamina(1);
                player.ChangeDefense(player.stamina);
                break;
        }
    }
}