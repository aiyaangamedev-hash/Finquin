using UnityEngine;

public class Attack2 : AttackCombo
{
    private float TimeforNext = 0.3f;
    private float starttime;
    private bool queuedAttack;

    public Attack2(Player player, PlayerStateMachine stateMachine, PlayerData playerData, string animBool)
        : base(player, stateMachine, playerData, animBool)
    {
    }

    public override void Enter()
    {
        base.Enter();
        if(player.GroundCheck())
        {
            player.SetVelocity(0);
            player.rb.gravityScale = 0;
        }

        duration = TimeforNext;
        starttime = Time.time;
        queuedAttack = false;
        player.ResetAttackInput();

        player.SpawnSlash2();
    }

    public override void LogicUpdate()
    {
        player.ResetDashInput();
        if(player.AttackPressed)
        {
            queuedAttack = true;
            player.ResetAttackInput();
        }

        if (Time.time >= starttime + TimeforNext)
        {
            if(queuedAttack)
            {
            stateMachine.ChangeState(player.Attack3State);
            }
            else{
                stateMachine.ChangeState(player.IdleState);
            }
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
        player.rb.gravityScale = 3f;
    }
}