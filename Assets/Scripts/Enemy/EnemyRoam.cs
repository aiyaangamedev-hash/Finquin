using UnityEngine;

public class EnemyRoam : EnemyState
{
    private float moveSpeed = 2f;
    private float moveX;
    private const float ArriveDistance = 0.15f;

    public EnemyRoam(Enemy enemy, EnemyStateMachine stateMachine, EnemyData enemyData, string animBool)
        : base(enemy, stateMachine, enemyData, animBool)
    {
    }

    public override void Enter()
    {
        base.Enter();
        
    }

    public override void LogicUpdate()
    {
        base.LogicUpdate();

        // Check for the player first
        if (enemy.playerTarget != null)
        {
            stateMachine.ChangeState(enemy.ChaseState);
            return;
        }

        // Horizontal distance only
        float dx = enemy.target.position.x - enemy.transform.position.x;

        if (Mathf.Abs(dx) < ArriveDistance)
        {
            enemy.target = (enemy.target == enemy.PointA) ? enemy.PointB : enemy.PointA;
            moveX = 0f;
            stateMachine.ChangeState(enemy.IdleState);
            return;
        }

        moveX = Mathf.Sign(dx);
    }

    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();

        enemy.Move(moveX * moveSpeed);
        enemy.CheckFacingDirection(moveX);
    }
}