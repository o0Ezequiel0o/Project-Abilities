using UnityEngine;
using Zeke.UI;
using Zeke.DamageSystem;
using VContainer;

public class HealthBarScreenLoader : MonoBehaviour
{
    [Header("Display")]
    [SerializeField] private UIWindow window;

    private ScreenHealthBar healthBar;
    private Damageable damageable;

    private IPlayerProvider playerProvider;

    [Inject]
    public void Construct(IPlayerProvider playerProvider)
    {
        this.playerProvider = playerProvider;
    }

    private void Awake()
    {
        healthBar = window.TryGetElement<ScreenHealthBar>("Health Bar");
    }

    private void Start()
    {
        playerProvider.OnLocalPlayerSpawned += UpdateInterface;

        if (playerProvider.LocalPlayer != null)
        {
            UpdateInterface(playerProvider.LocalPlayer);
        }
    }

    private void UpdateInterface(LocalPlayer localPlayer)
    {
        localPlayer.TryGetComponent(out damageable);
        damageable.OnAnyHealthUpdate += UpdateBar;
        damageable.OnHealthAdded += OnHealthAdded;

        InitializeBar();
        UpdateBar();
    }

    private void InitializeBar()
    {
        for (int i = 0; i < damageable.HealthTypesList.Count; i++)
        {
            HealthLayer extraHealth = damageable.HealthTypesList[i];
            HealthType extraHealthType = extraHealth.Type;
            healthBar.AddBar(extraHealthType, extraHealthType.Color);
        }
    }

    private void OnHealthAdded(HealthLayer health)
    {
        if (healthBar != null)
        {
            HealthType healthType = health.Type;
            healthBar.AddBar(healthType, healthType.Color, health.Current, health.Max.Value, null);
        }

        UpdateBar();
    }

    private void UpdateBar()
    {
        for (int i = 0; i < damageable.HealthTypesList.Count; i++)
        {
            HealthLayer extraHealth = damageable.HealthTypesList[i];
            healthBar.UpdateBar(extraHealth.Type, extraHealth.Current, extraHealth.Max.Value);
        }
    }
}