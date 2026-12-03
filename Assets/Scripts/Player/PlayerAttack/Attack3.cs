using UnityEngine;

public class Attack3 : AttackCombo
{
    private float TimeforNext = 0.7f;
    private float starttime;

    public Attack3(Player player, PlayerStateMachine stateMachine, PlayerData playerData, string animBool)
        : base(player, stateMachine, playerData, animBool)
    {
    }

    public override void Enter()
    {
        base.Enter();
        if (!player.GroundCheck())
        {
            player.rb.linearVelocity = Vector2.zero;
            player.rb.gravityScale = 0f;
        }

        duration = TimeforNext;
        starttime = Time.time;
        player.ResetAttackInput();
        player.ShouldKnockback = true;
        player.SpawnSlash3();
        
         
    }

    public override void LogicUpdate()
    {
        player.ResetDashInput();
        if (Time.time >= starttime + TimeforNext)
        {
            stateMachine.ChangeState(player.IdleState);
        }
        else if(Time.time >= starttime + 0.2f)
        {
            player.rb.gravityScale = 3f;
        }
    }

    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();

        player.rb.linearVelocity = Vector2.zero;
    }   

    public override void Exit()
    {
        base.Exit();
        player.ShouldKnockback = false;
    }

}