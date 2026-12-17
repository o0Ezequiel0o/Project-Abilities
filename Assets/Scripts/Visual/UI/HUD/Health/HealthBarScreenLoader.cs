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

        UpdateBar();
    }

    private void UpdateBar()
    {
        //healthBar.UpdateBar (
        //    damageable.CurrentHealth, damageable.MaxHealth.Value,
        //    damageable.Shield, damageable.MaxShield.Value,
        //    damageable.CombinedHealth
        //    );
    }
}