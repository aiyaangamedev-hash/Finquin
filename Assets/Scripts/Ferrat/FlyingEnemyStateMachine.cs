public class FlyingEnemyStateMachine
{
    public FlyingEnemyState CurrentState { get; private set; }

    public void Initialize(FlyingEnemyState state)
    {
        CurrentState = state;
        CurrentState.Enter();
    }

    public void ChangeState(FlyingEnemyState state)
    {
        CurrentState.Exit();
        CurrentState = state;
        CurrentState.Enter();
    }
}