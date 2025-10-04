using UnityEngine;

public class PlayerFightState : PlayerState
{
    private float timer;
    public PlayerFightState(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
    }


    public override void Enter()
    {
        base.Enter();
        timer = 0.7f;
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();
        timer -= Time.deltaTime;
        if (timer < 0)
        {
            stateMachine.ChangeState(player.idleState);
        }
    }
}
