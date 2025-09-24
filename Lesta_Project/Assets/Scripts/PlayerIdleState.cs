using UnityEngine;

public class PlayerIdleState : PlayerState
{
    public PlayerIdleState(Player player, StateMachine stateMachine, string stateName) : base(player, stateMachine, stateName) { }


    public override void Enter()
    {
        base.Enter();
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();

      /*  if (player.input.Player.Fight.WasPressedThisFrame())
        {
            player.stateMachine.ChangeState(player.fightState);
        }*/
    }
}
