using UnityEngine;
using System.Collections;
public class FightManager 
{
    private bool playerTurn;
    /*public static FightManager Instance;
    private void Awake()
    {
        Instance = this;
        DontDestroyOnLoad(Instance);
    }

    IEnumerator MyCoroutine(float time)
    {
        yield return new WaitForSeconds(time);
    }
    private void ApplyPlayerFeature(Player player, Enemy enemy)
    {
        player.currentFeature.OnLevelUp(player, enemy, player.classProgress[player.currentFeature.ClassName].level);
    }
    public void StartFight(Player player, Enemy enemy)
    {
       if (player.agility >= enemy.agility)
       {
            playerTurn = true;
       }
        while (IsFighting(player, enemy)) { 
            ApplyPlayerFeature(player, enemy);
            
            if (playerTurn) { 
                int hitChance = Random.Range(1, player.agility + enemy.agility);
                player.stateMachine.ChangeState(player.fightState);
                StartCoroutine(MyCoroutine(2f));
                player.moveAmount++;
                if (hitChance > enemy.agility) { 
                    enemy.Hurt(player.weaponDamage + player.damage);
                }
                else
                {
                    enemy.Hurt(0);
                }
                playerTurn = false;
            }
            
            else
            {
                int hitChance = Random.Range(1, player.agility + enemy.agility);
                enemy.stateMachine.ChangeState(enemy.fightState);
                StartCoroutine(MyCoroutine(2f));
                if (hitChance > player.agility)
                {
                    player.Hurt(enemy.weaponDamage + enemy.strength);
                }
                else
                {
                    player.Hurt(enemy.weaponDamage + enemy.strength);
                }
                playerTurn = true;
            }
        }

        if (Win(player, enemy))
        {

        }
        else
        {

        }
    }

    public bool Win(Player player, Enemy enemy)
    {
        return player.health > 0 && enemy.health <= 0;
    }

    public bool IsFighting(Player player, Enemy enemy)
    {
        return enemy.health >= 0 && player.health >= 0;
    }*/
}
