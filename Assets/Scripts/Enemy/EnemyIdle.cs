using UnityEngine;

public class EnemyIdle : EnemyState
{
   public EnemyIdle(Enemy enemy, EnemyStateMachine stateMachine, EnemyData enemyData, string animBool)
        : base(enemy, stateMachine, enemyData, animBool)
        {}

        private float IdleTime = 1f;
         private float idlest;
         private Vector2 dir;
         

        public override void Enter()
        {
            base.Enter();
            idlest = Time.time;

        }

        public override void LogicUpdate()
        {
            base.LogicUpdate();
            dir = (enemy.target.position - enemy.transform.position).normalized;


            if(Time.time >= idlest + IdleTime)
            {
                if(enemy.playerTarget != null)
                {
                    stateMachine.ChangeState(enemy.ChaseState);
                }
                if(enemy.playerTarget == null)
                {
                    stateMachine.ChangeState(enemy.EnemyRoamState);
                }
                

            }
        }
        public override void PhysicsUpdate()
        {
            enemy.Move(0);
            if(enemy.playerTarget == null)
            {
            enemy.CheckFacingDirection(-dir.x);
            }
             else
            {
                float xDir = enemy.playerTarget.position.x - enemy.transform.position.x;
                enemy.CheckFacingDirection(xDir);
            }   

            
        }
}
