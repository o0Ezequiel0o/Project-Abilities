using VContainer;
using Zeke.UpgradeSystem;

public interface IPassive : IUpgradable
{
    public PassiveData Data { get; }

    public int Level { get; }

    public void Inject(IObjectResolver resolver);

    public void Initialize();

    public void Update();

    public void LateUpdate();

    public void OnRemove();
}