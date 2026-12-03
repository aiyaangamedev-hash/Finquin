using UnityEngine;

public class PlayerMove : PlayerState
{
    private float moveX;
    private float moveSpeed = 5;

    public PlayerMove(Player player, PlayerStateMachine stateMachine, PlayerData playerData, string animBool)
        : base(player, stateMachine, playerData, animBool)
    {
    }

    public override void Enter()
    {
        base.Enter();
        
    }

    public override void LogicUpdate()
    {
        base.LogicUpdate();

         moveX = player.MoveInput.x;
         player.CheckFacingDirection(moveX);   

        if (moveX == 0)
        {
            stateMachine.ChangeState(player.IdleState);
        }

          if (player.JumpPressed && player.GroundCheck())
        {
            player.ResetJumpInput();

            stateMachine.ChangeState(player.JumpState);
            return;
            
        }
        if(player.DashPressed && player.CanDash()){
            player.ResetDashInput();
            stateMachine.ChangeState(player.DashState);
            return;
        }
        if(player.AttackPressed)
        {
            stateMachine.ChangeState(player.Attack1State);
        }
    }

    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();

        player.SetVelocity(moveX * moveSpeed);
    }
}
