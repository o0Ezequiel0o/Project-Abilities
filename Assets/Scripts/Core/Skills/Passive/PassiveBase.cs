using VContainer;

public abstract class PassiveBase : IPassive
{
    public abstract PassiveData Data { get; }

    public int Level { get; private set; } = 1;

    protected PassiveController controller;

    public PassiveBase(PassiveController passiveController)
    {
        controller = passiveController;
    }

    public virtual void Inject(IObjectResolver resolver)
    {
        resolver.Inject(this);
    }

    public void Initialize()
    {
        Awake();
    }

    public virtual void Awake() { }

    public virtual void OnRemove() { }

    public virtual void Update() { }

    public virtual void LateUpdate() { }

    public void Upgrade(int levels)
    {
        Level += levels;
        UpgradeInternal(levels);
    }

    protected virtual void UpgradeInternal(int levels) { }
}