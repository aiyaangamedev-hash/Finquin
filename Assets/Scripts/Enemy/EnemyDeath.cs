using UnityEngine;

public class EnemyDeath : EnemyState
{
    public EnemyDeath(Enemy enemy, EnemyStateMachine stateMachine, EnemyData enemyData, string animBool)
        : base(enemy, stateMachine, enemyData, animBool)
        {
        }

        public override void Enter()
        {
            base.Enter();
            enemy.flash.StartFlash();
            enemy.DestroyEnemy();
        }
}
