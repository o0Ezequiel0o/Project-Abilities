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

    private Run run;

    [Inject]
    public void Construct(Run run)
    {
        this.run = run;
        run.OnPlayerAdded += OnPlayerAdded;
    }

    private void Awake()
    {
        healthBar = window.TryGetElement<ScreenHealthBar>("Health Bar");
    }

    private void OnPlayerAdded(Player newPlayer)
    {
        run.OnPlayerAdded -= OnPlayerAdded;

        bool playerHasRequiredComponents = newPlayer.TryGetComponent(out damageable);

        if (!playerHasRequiredComponents) return;

        damageable.OnAnyHealthUpdate += UpdateBar;

        UpdateBar();
    }

    private void UpdateBar()
    {
        healthBar.UpdateBar (
            damageable.Health, damageable.MaxHealth.Value,
            damageable.Shield, damageable.MaxShield.Value,
            damageable.CombinedHealth
            );
    }
}