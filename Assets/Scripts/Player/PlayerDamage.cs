using UnityEngine;

public class PlayerDamage : PlayerState
{
    private float hitthrust = 6f;
    private float starttime;
    private float knocktime = 0.1f;
    private float knockbackthrust = 1.3f;
    public PlayerDamage(Player player, PlayerStateMachine stateMachine, PlayerData playerData, string animBool)
        : base(player, stateMachine, playerData, animBool)
    {
    }

    public override void Enter()
    {
        base.Enter();
        starttime = Time.time;

        if (player.damageSource != null)
        {
            if (player.damageSource.gameObject.layer == LayerMask.NameToLayer("Hazard"))
                player.GetSpikeKnockBack(knockbackthrust);
            else
                player.GetKnockBack(player.damageSource, hitthrust);
        }
        
    }

    public override void LogicUpdate()
    {
        base.LogicUpdate();

    if(Time.time >= starttime + knocktime)
    {
        stateMachine.ChangeState(player.IdleState);
    }
    }
}