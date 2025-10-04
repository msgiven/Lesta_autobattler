using UnityEngine;

public class EnemyHurtState : EnemyState
{
    private float timer;
    public EnemyHurtState(Enemy enemy, StateMachine stateMachine, string animBoolName) : base(enemy, stateMachine, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        timer = 0.2f;
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();
        timer -= Time.deltaTime;
        if (timer < 0.0f) { 
            stateMachine.ChangeState(enemy.idleState);
        }
    }
}
