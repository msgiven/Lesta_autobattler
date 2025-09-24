using System.Globalization;
using UnityEngine;

public abstract class PlayerState : EntityState
{
    protected Player player;
    protected PlayerInputSet input;
    public PlayerState(Player player, StateMachine stateMachine, string animBoolName) : base (stateMachine, animBoolName)
    {
        this.player = player;
        animator = player.animator;
        input = player.input;
    }

}
