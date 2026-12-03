public class EnemyState
{
    protected Enemy enemy;
    protected EnemyStateMachine stateMachine;
    protected EnemyData enemyData;
    private string animBool;

    public EnemyState(Enemy enemy, EnemyStateMachine stateMachine, EnemyData enemyData, string animBool)
    {
        this.enemy = enemy;
        this.stateMachine = stateMachine;
        this.enemyData = enemyData;
        this.animBool = animBool;
    }

    public virtual void Enter() => enemy.Anim.SetBool(animBool, true);
    public virtual void Exit() => enemy.Anim.SetBool(animBool, false);
    public virtual void LogicUpdate() { }
    public virtual void PhysicsUpdate() { }
}