using UnityEngine;
using Zeke.Entities;

public abstract class BaseAI : MonoBehaviour, IEntityController
{
    public StateMachine StateMachine { get; private set; } = new StateMachine();

    public abstract State DefaultState { get; }

    public virtual void SetActiveState(bool state)
    {
        enabled = state;
    }

    protected abstract void CreateStates();

    protected virtual void Start()
    {
        CreateStates();
        StateMachine.ChangeState(DefaultState);
    }

    protected virtual void Update()
    {
        StateMachine.Update();
    }

    protected virtual void LateUpdate()
    {
        StateMachine.LateUpdate();
    }

    protected virtual void OnDestroy()
    {
        StateMachine?.Destroy();
    }
}