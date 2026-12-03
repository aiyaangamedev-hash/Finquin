using UnityEngine;

public class FlyingEnemyState 
{
    protected FlyingEnemy flyingemy;
    protected FlyingEnemyStateMachine stateMachine;
    private string animbool;

    public FlyingEnemyState(FlyingEnemy flyingemy , FlyingEnemyStateMachine stateMachine , string animbool)
    {
        this.flyingemy = flyingemy;
        this.stateMachine = stateMachine;
        this.animbool = animbool;
    }

    public virtual void Enter()
    {
        flyingemy.Anim.SetBool(animbool,true);
    }

    public virtual void LogicUpdate(){}
    public virtual void PhysicsUpdate(){}
    public virtual void Exit()
    {
        flyingemy.Anim.SetBool(animbool,false);
    }
}
