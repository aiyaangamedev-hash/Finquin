using UnityEngine;

public class FlyEnemyDamage : FlyingEnemyState
{
    
    private float hitthrust = 0.5f;
    private float starttime;
    private float knocktime = 0.1f;

    public FlyEnemyDamage(FlyingEnemy flyingemy, FlyingEnemyStateMachine stateMachine, string animbool)
        : base(flyingemy, stateMachine, animbool)
    {
    }

    public override void Enter()
    {
        base.Enter();
        starttime = Time.time;
        flyingemy.flash.StartFlash();
    }

    public override void LogicUpdate()
    {
        base.LogicUpdate();
        flyingemy.GetKnockBack(Player.Instance.transform , hitthrust);
        
    

    if(Time.time >= starttime + knocktime)
    {
        stateMachine.ChangeState(flyingemy.FlyEnemyIdleState);
    }
    }

    public override void PhysicsUpdate()
    {
        if(Time.time >= starttime + 0.2)
            {
                flyingemy.MOVE(Vector2.zero, 0);
            } 
    }
}    