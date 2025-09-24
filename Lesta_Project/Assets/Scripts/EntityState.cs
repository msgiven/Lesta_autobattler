using UnityEngine;

public abstract class EntityState
{
    protected StateMachine stateMachine;
    protected string animBoolName;  
    protected Animator animator;

    protected EntityState(StateMachine stateMachine, string animBoolName)
    {
        this.stateMachine = stateMachine;
        this.animBoolName = animBoolName;
    }

    public virtual void Enter()
    {
        animator.SetBool(animBoolName, true);

    }

    public virtual void Update()
    {

    }
    public virtual void Exit()
    {
        animator.SetBool(animBoolName, false);
    }

}
