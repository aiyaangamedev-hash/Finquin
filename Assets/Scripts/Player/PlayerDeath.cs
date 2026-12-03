using UnityEngine;

public class PlayerDeath : PlayerState
{

    public PlayerDeath(Player player, PlayerStateMachine stateMachine, PlayerData playerData, string animBool)
        : base(player, stateMachine, playerData, animBool)
    {
    }
}