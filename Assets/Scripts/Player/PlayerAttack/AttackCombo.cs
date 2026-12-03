using UnityEngine;

public class AttackCombo : PlayerState
{
    protected float duration;

    public AttackCombo(Player player, PlayerStateMachine stateMachine,
        PlayerData playerData, string animBool)
        : base(player, stateMachine, playerData, animBool)
    {
    }

    public override void Enter()
    {
        startTime = Time.time;
    }

    public override void Exit()
    {
    }
}