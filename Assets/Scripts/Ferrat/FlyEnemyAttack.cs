using UnityEngine;

public class FlyEnemyAttack : FlyingEnemyState
{
    private float attackDuration = 0.3f;
    private float startTime;
    private float attackDistance;
    private Vector2 Dir;

    public FlyEnemyAttack(FlyingEnemy flyingemy, FlyingEnemyStateMachine stateMachine, string animbool)
        : base(flyingemy, stateMachine, animbool)
    {
    }

    public override void Enter()
    {
        base.Enter();
        
        startTime = Time.time;
        Dir = (Vector2)flyingemy.playerTarget.position - (Vector2)flyingemy.transform.position;
        flyingemy.MOVE(Dir, 0);
    }

    public override void LogicUpdate()
    {
        base.LogicUpdate();
        
        if(flyingemy.playerTarget == null)
        {
            stateMachine.ChangeState(flyingemy.FlyEnemyRoamState);
            return;
        }
       if(Time.time >= startTime + attackDuration)
       {
            stateMachine.ChangeState(flyingemy.FlyEnemyIdleState);
            return;
       } 

    }
}