using UnityEngine;

public class EnemyChase : EnemyState
{

    private float moveSpeed = 4f;
    private float moveX;
    private float attackDistance= 1f;

    public EnemyChase(Enemy enemy, EnemyStateMachine stateMachine, EnemyData enemyData, string animBool)
        : base(enemy, stateMachine, enemyData, animBool)
        {
        }

        public override void Enter()
        {

        }

        public override void LogicUpdate()
        {
            base.LogicUpdate();
           

            if(enemy.playerTarget == null)
            {
                stateMachine.ChangeState(enemy.EnemyRoamState);
                return;
            }

            float distance = Vector2.Distance(enemy.transform.position, enemy.playerTarget.position);
            moveX = Mathf.Sign(enemy.playerTarget.position.x - enemy.transform.position.x);

             if(distance <= attackDistance)
             {
                stateMachine.ChangeState(enemy.AttackState);
                return;
             }    
             
            
        }

        public override void PhysicsUpdate()
        {
            base.PhysicsUpdate();
            enemy.Move(moveX * moveSpeed);
            enemy.CheckFacingDirection(moveX);
        }
}
