using UnityEngine;
using VContainer;
using Zeke.DamageSystem;

public class RunStatTracker : MonoBehaviour
{
    private float damageDealt;
    private float damageTaken;

    private IPlayerProvider playerProvider;

    [Inject]
    public void Construct(IPlayerProvider playerProvider)
    {
        this.playerProvider = playerProvider;
    }

    private void Start()
    {
        LocalPlayer player = playerProvider.LocalPlayer;

        if (player != null)
        {
            OnLocalPlayerSpawned(player);
        }

        playerProvider.OnLocalPlayerSpawned += OnLocalPlayerSpawned;
    }

    private void OnLocalPlayerSpawned(LocalPlayer player)
    {
        if (player.TryGetComponent(out Damageable damageable))
        {
            damageable.onPostTakeDamage.Subscribe(OnPostTakeDamage);
        }

        if (player.TryGetComponent(out DamageableEventListener damageableEventListener))
        {
            damageableEventListener.OnPostDealDamage.Subscribe(OnPostDealDamage);
        }
    }

    private void OnPostTakeDamage(IPostDealDamageEvent damageEvent)
    {
        damageTaken += damageEvent.UncappedDamageDealt;
    }

    private void OnPostDealDamage(IPostDealDamageEvent damageEvent)
    {
        damageDealt += damageEvent.UncappedDamageDealt;
    }
}