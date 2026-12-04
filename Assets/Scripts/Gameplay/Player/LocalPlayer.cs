using UnityEngine;
using VContainer;

public class LocalPlayer : MonoBehaviour
{
    [field: SerializeField] public string Name { get; private set; }

    private IPlayerRegister playerRegister;

    [Inject]
    public void Construct(IPlayerRegister playerRegister)
    {
        this.playerRegister = playerRegister;
    }

    private void Start()
    {
        playerRegister.Register(this);
    }

    private void OnEnable()
    {
        if (didStart)
        {
            playerRegister.Register(this);
        }
    }

    private void OnDisable()
    {
        playerRegister?.Unregister(this);
    }
}