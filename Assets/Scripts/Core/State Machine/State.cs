public abstract class State
{
    public virtual void Exit() { }

    public virtual void Enter() { }

    public virtual void Update() { }

    public virtual void LateUpdate() { }

    public virtual void Destroy() { }
}