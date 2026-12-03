using UnityEngine;

public class PlayerState
{
    protected Player player;
    protected PlayerStateMachine stateMachine;
    protected PlayerData playerData;

    protected float startTime;
    protected string animBool;

    public PlayerState(Player player, PlayerStateMachine stateMachine, PlayerData playerData, string animBool)
    {
        this.player = player;
        this.stateMachine = stateMachine;
        this.playerData = playerData;
        this.animBool = animBool;
    }

    public virtual void Enter()
    {
        DoCheck();
        startTime = Time.time;
        player.Anim.SetBool(animBool, true);
    }

    public virtual void Exit()
    {
        player.Anim.SetBool(animBool, false);
    }

    public virtual void LogicUpdate()
    {

    }

    public virtual void PhysicsUpdate()
    {
        DoCheck();
    }

    public virtual void DoCheck()
    {

    }
}