using UnityEngine;

public class LevelManager : MonoBehaviour
{
    Player player;
    Enemy enemy;
    LevelManager(Player player, Enemy enemy)
    {
        this.player = player;
        this.enemy = enemy;
    }

    public void GameStart()
    {
       // player.stateMachine.ChangeState(FightState);
    }
}
