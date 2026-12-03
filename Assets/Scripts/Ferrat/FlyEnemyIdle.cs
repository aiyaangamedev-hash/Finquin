using UnityEngine;

public class FlyEnemyIdle : FlyingEnemyState 
{
    
    private float startingT;
    private float Duration = 1f;
    private Vector2 dir;
    private Vector2 AttackDir;


    public FlyEnemyIdle(FlyingEnemy flyingemy , FlyingEnemyStateMachine stateMachine , string animbool)
    : base(flyingemy, stateMachine, animbool) 
    {
    }

    public override void Enter()
    {
        base.Enter();
        startingT = Time.time;
    }

    public override void LogicUpdate()
    {
        base.LogicUpdate();
        dir = flyingemy.Target - (Vector2)flyingemy.transform.position; 
        
        if(Time.time >= startingT + Duration)
        {
            if(flyingemy.playerTarget != null)
            {
                stateMachine.ChangeState(flyingemy.FlyEnemyChaseState);
            }
            else if(flyingemy.playerTarget == null)
            {
            stateMachine.ChangeState(flyingemy.FlyEnemyRoamState);
            }
        }
    }
    
    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();
        if(flyingemy.playerTarget == null)
        {
            flyingemy.MOVE(-dir ,0);
        }
        if(flyingemy.playerTarget != null && flyingemy.Sprite.flipX == false)
        {
            flyingemy.MOVE(dir ,0);
        }
        else if(flyingemy.playerTarget != null && flyingemy.Sprite.flipX == true)
        {
            flyingemy.MOVE(-dir, 0);
        }
    }
}
