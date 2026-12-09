using UnityEngine;
using VContainer;
using VContainer.Unity;

public class SpawnOnHeartAmount : MonoBehaviour
{
    [SerializeField] private Transform parent;
    [SerializeField] private GameObject spawn;
    [SerializeField] private int requiredAmount;

    private IObjectResolver resolver;
    private HeartMessageManager heartMessageManager;

    [Inject]
    public void Construct(IObjectResolver resolver, HeartMessageManager heartMessageManager)
    {
        this.resolver = resolver;
        this.heartMessageManager = heartMessageManager;
    }

    private void Start()
    {
        heartMessageManager.OnHeartSpawned += CheckAmount;
    }

    private void OnDestroy()
    {
        if (heartMessageManager != null)
        {
            heartMessageManager.OnHeartSpawned -= CheckAmount;
        }    
    }

    private void CheckAmount()
    {
        if (heartMessageManager.Counter >= requiredAmount)
        {
            heartMessageManager.OnHeartSpawned -= CheckAmount;
            resolver.Instantiate(spawn, parent);
        }
    }
}