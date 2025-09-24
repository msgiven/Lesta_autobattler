using UnityEngine;

public class PlayerHurtState : PlayerState
{
    private float timer;
    private float hurtDuration = 0.2f; // длительность анимации в секундах

    public PlayerHurtState(Player player, StateMachine stateMachine, string animBoolName)
        : base(player, stateMachine, animBoolName) { }

    public override void Enter()
    {
        base.Enter();
        timer = 0f;
    }

    public override void Update()
    {
        base.Update();
        timer += Time.deltaTime;

        if (timer >= hurtDuration)
        {
            stateMachine.ChangeState(player.idleState);
        }
    }
}
