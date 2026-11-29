using UnityEngine;
using Zeke.UI;
using Zeke.DamageSystem;

public class HealthBarScreenLoader : MonoBehaviour
{
    [Header("Display")]
    [SerializeField] private UIWindow window;

    private ScreenHealthBar healthBar;
    private Damageable damageable;

    private void Awake()
    {
        Run.Instance.OnPlayerAdded += OnPlayerAdded;
        healthBar = window.TryGetElement<ScreenHealthBar>("Health Bar");
    }

    private void OnPlayerAdded(Player newPlayer)
    {
        Run.Instance.OnPlayerAdded -= OnPlayerAdded;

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