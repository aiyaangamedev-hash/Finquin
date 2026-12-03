using UnityEngine;

public class FlyEnemyChase : FlyingEnemyState 
{
    private float speed = 2.7f;
    private float attackRange = 0.2f;
    private Vector2 chaseDirection;
    
    public FlyEnemyChase(FlyingEnemy flyingemy , FlyingEnemyStateMachine stateMachine , string animbool)
    : base(flyingemy, stateMachine, animbool) 
    {
    }

    public override void LogicUpdate()
    {
        base.LogicUpdate();
        if(flyingemy.playerTarget == null)
        {
            stateMachine.ChangeState(flyingemy.FlyEnemyRoamState);
            return;
        }
        float distance = Vector2.Distance(flyingemy.transform.position,flyingemy.playerTarget.position);

        if(distance <= attackRange)
        {
            stateMachine.ChangeState(flyingemy.FlyEnemyAttackState);
            return;
        }

        chaseDirection = flyingemy.playerTarget.position - flyingemy.transform.position;

    }   
    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();
        flyingemy.MOVE(chaseDirection, speed);
    }
}    