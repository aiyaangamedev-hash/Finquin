using UnityEngine;

public class FlyEnemyRoam : FlyingEnemyState
{
    private Vector2 moveDirection;
    private float speed = 2f;

    public FlyEnemyRoam(FlyingEnemy flyingemy, FlyingEnemyStateMachine stateMachine, string animBool)
        : base(flyingemy, stateMachine, animBool)
    {
    }

    public override void Enter()
    {
        base.Enter();
    }

    public override void LogicUpdate()
    {
        base.LogicUpdate();

        if (flyingemy.playerTarget != null)
        {
            stateMachine.ChangeState(flyingemy.FlyEnemyChaseState);
            return;
        }

        moveDirection = flyingemy.Target - (Vector2)flyingemy.transform.position;
        float distance = Vector2.Distance(flyingemy.transform.position, flyingemy.Target);

        if (distance < 1f && flyingemy.Target == (Vector2)flyingemy.pointA.position)
        {
            flyingemy.Target = flyingemy.pointB.position;
            stateMachine.ChangeState(flyingemy.FlyEnemyIdleState);   
        }
        
        else if (distance < 1f && flyingemy.Target == (Vector2)flyingemy.pointB.position)
        {
            flyingemy.Target = flyingemy.pointA.position;
            stateMachine.ChangeState(flyingemy.FlyEnemyIdleState);
        }
    }

    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();
        flyingemy.MOVE(moveDirection, speed);
    }

    public override void Exit()
    {
        base.Exit();
    }
}