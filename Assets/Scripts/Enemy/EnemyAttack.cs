using UnityEngine;

public class EnemyAttack : EnemyState
{
    public EnemyAttack(Enemy enemy, EnemyStateMachine stateMachine, EnemyData enemyData, string animBool)
        : base(enemy, stateMachine, enemyData, animBool)
        {}
        private float attackDuration= 0.5f;
        private float Sttime;
        private float distance;
        private float dx;

        public override void Enter()
        {
            base.Enter();
            Sttime = Time.time;
            enemy.Move(0f);
            enemy.SetSorting();

            
        }

        public override void LogicUpdate()
        {

            base.LogicUpdate();

            dx = enemy.playerTarget.position.x - enemy.transform.position.x;
            

            if (enemy.playerTarget == null)
            {
                stateMachine.ChangeState(enemy.EnemyRoamState);
                return;
            }
            
            distance = Vector2.Distance(enemy.transform.position, enemy.playerTarget.position);

            if(distance > 1.1f)
            {
                stateMachine.ChangeState(enemy.EnemyRoamState);
                return;
            }
            if(Time.time >= Sttime + attackDuration)
            {    
                stateMachine.ChangeState(enemy.IdleState);
            }
        }

        public override void PhysicsUpdate()
        {
            enemy.Move(0);
            enemy.CheckFacingDirection(dx);
        }

        public override void Exit()
        {
            base.Exit();
            enemy.ResetSort();

        }
}
