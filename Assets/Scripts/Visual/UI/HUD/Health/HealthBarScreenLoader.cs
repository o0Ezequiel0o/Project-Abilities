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
        HealthType healthType = damageable.Settings.Health;
        healthBar.AddBar(healthType, healthType.Color);

        for (int i = 0; i < damageable.ExtraHealthTypesList.Count; i++)
        {
            Health extraHealth = damageable.ExtraHealthTypesList[i];
            HealthType extraHealthType = extraHealth.Type;
            healthBar.AddBar(extraHealthType, extraHealthType.Color);
        }
    }

    private void OnHealthAdded(Health health)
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
        HealthType healthType = damageable.Settings.Health;
        healthBar.UpdateBar(healthType, damageable.CurrentHealth, damageable.Health.Max.Value);

        for (int i = 0; i < damageable.ExtraHealthTypes.Count; i++)
        {
            Health extraHealth = damageable.ExtraHealthTypesList[i];
            healthBar.UpdateBar(extraHealth.Type, extraHealth.Current, extraHealth.Max.Value);
        }
    }
}