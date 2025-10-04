using UnityEngine;

public class WarriorFeature : IClassFeature
{
    public string ClassName => "Warrior";

    public void OnLevelUp(Player player, Enemy enemy, int level)
    {
        switch (level) {
            case 1:
                if(GameManager.Instance.playerMovementAmount == 0)
                {
                    player.ChangeWeaponDamage(player.initialWeaponDamage);
                }
                else
                {
                    player.ChangeWeaponDamage(0);
                }
                break;
            case 2:
                if (player.damage > enemy.damage)
                {
                    player.ChangeDefense(3);
                }
                break;
            case 3:
                player.ChangeDamage(1);
                break;
        }
    }
}
