using UnityEngine;

public class EnemyFightState : EnemyState
{
    private float timer;
    public EnemyFightState(Enemy enemy, StateMachine stateMachine, string animBoolName) : base(enemy, stateMachine, animBoolName) {}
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
        if (timer < 0) { 
            stateMachine.ChangeState(enemy.idleState);
        }
    }
}
