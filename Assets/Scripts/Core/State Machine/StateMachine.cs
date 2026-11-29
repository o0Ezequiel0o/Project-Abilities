public class StateMachine
{
    protected State currentState;

    public virtual void Enter()
    {
        currentState?.Enter();
    }

    public virtual void Exit()
    {
        currentState?.Exit();
    }

    public virtual void Update()
    {
        currentState?.Update();
    }

    public virtual void LateUpdate()
    {
        currentState?.LateUpdate();
    }

    public virtual void ChangeState(State newState)
    {
        if (currentState == newState) return;

        currentState?.Exit();
        currentState = newState;
        currentState?.Enter();
    }

    public virtual void Destroy()
    {
        currentState?.Exit();
        currentState?.Destroy();
        currentState = null;
    }
}