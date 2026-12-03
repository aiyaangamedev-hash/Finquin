using UnityEngine;

public class EnemyHurt : EnemyState
{
    public EnemyHurt(Enemy enemy, EnemyStateMachine stateMachine, EnemyData enemyData, string animBool)
        : base(enemy, stateMachine, enemyData, animBool)
        {
        }
        private float starT;
        private float duration = 0.5f;

        public override void Enter()
        {
            base.Enter();
            starT = Time.time;
            enemy.flash.StartFlash();
        }

        public override void LogicUpdate()
        {
            base.LogicUpdate();
            if(Time.time >= starT + duration)
            {
                if(enemy.playerTarget != null){
                    stateMachine.ChangeState(enemy.ChaseState);
                }
                if(enemy.playerTarget == null){
                    stateMachine.ChangeState(enemy.EnemyRoamState);
                }
            }
            
        }
        public override void PhysicsUpdate()
        {
            if(Time.time >= starT + 0.2)
            {
                enemy.Move(0);
            }    
        }

}
