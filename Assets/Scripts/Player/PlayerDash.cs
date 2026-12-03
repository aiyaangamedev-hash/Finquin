using UnityEngine;

public class PlayerDash : PlayerState
{

    private float dashtime = 0.15f;
    private float starttime;
    private float dashspeed = 30f;

    public PlayerDash(Player player, PlayerStateMachine stateMachine, PlayerData playerData, string animBool)
        : base(player, stateMachine, playerData, animBool)
    {
    }

    public override void Enter(){

    base.Enter();
    starttime = Time.time;
    player.DashStarted();

    Physics2D.IgnoreLayerCollision(
    LayerMask.NameToLayer("player"),
    LayerMask.NameToLayer("Enemy"),
    true);

    }

    public override void LogicUpdate(){
        base.LogicUpdate();

        if(Time.time >= starttime + dashtime)
        {
            stateMachine.ChangeState(player.IdleState);
        }

    }

    public override void PhysicsUpdate(){
        base.PhysicsUpdate();
        player.SetDashVelocity(player.FacingDirection * dashspeed);
    }

    public override void Exit(){
        base.Exit();
        player.DashFinished();
        Physics2D.IgnoreLayerCollision(
        LayerMask.NameToLayer("player"),
        LayerMask.NameToLayer("Enemy"),
        false);
    }


}
