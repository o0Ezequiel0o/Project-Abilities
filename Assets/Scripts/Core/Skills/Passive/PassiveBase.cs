using VContainer;
using Zeke.UpgradeSystem;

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

    void IUpgradable.Upgrade(int levels)
    {
        Level += levels;
        OnUpgrade(levels);
    }

    protected virtual void OnUpgrade(int levels) { }
}