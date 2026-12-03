using UnityEngine;

public class PlayerJump : PlayerState
{
    private float jumpspeed = 20f;
    private float moveSpeed = 5f;

   public PlayerJump(Player player, PlayerStateMachine stateMachine, PlayerData playerData, string animBool)
        : base(player, stateMachine, playerData, animBool)
    {
    }

    public override void Enter(){
        base.Enter();
         
        player.SetVelocityY(jumpspeed);
    }

    public override void LogicUpdate(){

        base.LogicUpdate();

        player.CheckFacingDirection(player.MoveInput.x);

        if(player.rb.linearVelocity.y <= 0f && player.GroundCheck())
        {
            stateMachine.ChangeState(player.IdleState);
        }
        
        if(player.DashPressed)
        {
            player.ResetDashInput();
            stateMachine.ChangeState(player.DashState);
            return;
        }
        if(player.AttackPressed)
        {
            player.SetVelocityY(0);
            stateMachine.ChangeState(player.Attack1State);
        }
    }

    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();
        player.SetVelocity(player.MoveInput.x * moveSpeed);
    }


}
