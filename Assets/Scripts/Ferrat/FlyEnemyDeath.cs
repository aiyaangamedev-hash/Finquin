using UnityEngine;

public class FlyEnemyDeath : FlyingEnemyState
{
    private float deathDuration = 0.5f;
    private float startTime;
    private float hitthrust = 0.1f;

    public FlyEnemyDeath(FlyingEnemy flyingemy, FlyingEnemyStateMachine stateMachine, string animbool)
        : base(flyingemy, stateMachine, animbool)
    {
    }

    public override void Enter()
    {
        base.Enter();
        startTime = Time.time;
    }
    public override void LogicUpdate()
    {
        base.LogicUpdate();

        flyingemy.GetKnockBack(Player.Instance.transform , hitthrust);
     
        if (Time.time >= startTime + deathDuration)
        {
           Object.Destroy(flyingemy.gameObject);
        }
        }
}    