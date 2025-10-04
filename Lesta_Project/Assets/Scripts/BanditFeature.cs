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
                    player.ChangeDamage(1);
                }
                break;
            case 2:
                player.ChangeAgility(1);
                break;
            case 3:
                player.ChangeDamage(GameManager.Instance.playerMovementAmount -1);
                break;
        }
    }
}
