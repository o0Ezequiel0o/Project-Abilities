using VContainer;

public interface IPassive
{
    public PassiveData Data { get; }

    public int Level { get; }

    public void Inject(IObjectResolver resolver);

    public void Initialize();

    public void Update();

    public void LateUpdate();

    public void OnRemove();

    public void Upgrade(int levels);
}