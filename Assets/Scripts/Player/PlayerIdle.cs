using UnityEngine;

public class PlayerIdle : PlayerState
{
    public PlayerIdle(Player player, PlayerStateMachine stateMachine, PlayerData playerData, string animBool)
        : base(player, stateMachine, playerData, animBool)
    {

    }

    public override void LogicUpdate(){

        base.LogicUpdate();

        float moveX = player.MoveInput.x;

        if( moveX != 0){
            stateMachine.ChangeState(player.MoveState);
        }

        if (player.JumpPressed && player.GroundCheck())
        {
            player.ResetJumpInput();
            stateMachine.ChangeState(player.JumpState);
            return;
        }

        if(player.DashPressed && player.CanDash())
        {
            player.ResetDashInput();
            stateMachine.ChangeState(player.DashState);
            return;
        }
        if(player.AttackPressed)
        {
            stateMachine.ChangeState(player.Attack1State);
        }

    }
    public override void PhysicsUpdate(){

        base.PhysicsUpdate();
        player.SetVelocity(0);
    }
}