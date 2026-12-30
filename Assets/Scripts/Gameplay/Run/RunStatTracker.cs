using System.Collections.Generic;
using UnityEngine;
using VContainer;
using Zeke.DamageSystem;
using Zeke.Entities;

public class RunStatTracker : MonoBehaviour
{
    public float RunTimer { get; private set; }

    private float damageDealt;
    private float damageTaken;

    private float minionDamageDealt;

    private IPlayerProvider playerProvider;
    private EntityOwnership playerOwnership;
    private readonly HashSet<EntityOwnership> trackedNodes = new();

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

    private void Update()
    {
        RunTimer += Time.deltaTime;
    }

    private void OnDestroy()
    {
        playerProvider?.OnLocalPlayerSpawned -= OnLocalPlayerSpawned;

        if (playerOwnership != null)
        {
            UnsubscribeMinionsRecursively(playerOwnership);
        }
    }

    private void OnLocalPlayerSpawned(LocalPlayer player)
    {
        if (playerOwnership != null)
        {
            UnsubscribeMinionsRecursively(playerOwnership);
            playerOwnership = null;
        }

        if (player.TryGetComponent(out Damageable damageable))
        {
            damageable.onPostTakeDamage.Subscribe(OnPostTakeDamage);
        }

        if (player.TryGetComponent(out DamageableEventListener damageableEventListener))
        {
            damageableEventListener.OnPostDealDamage.Subscribe(OnPostDealDamage);
        }

        if (player.TryGetComponent(out playerOwnership))
        {
            SubscribeMinionsRecursively(playerOwnership);
        }
        else
        {
            Debug.LogWarning($"{player.name} does not implement {nameof(EntityOwnership)}, minions will not be tracked.");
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

    private void OnPostDealDamageMinion(IPostDealDamageEvent damageEvent)
    {
        minionDamageDealt += damageEvent.UncappedDamageDealt;
    }

    private void SubscribeMinionsRecursively(EntityOwnership node)
    {
        if (node == null || !trackedNodes.Add(node)) return;

        node.OwnedChanged += OnOwnedChanged;

        if (node != playerOwnership && node.TryGetComponent(out DamageableEventListener damageableEventListener))
        {
            damageableEventListener.OnPostDealDamage.Subscribe(OnPostDealDamageMinion);
        }

        IReadOnlyList<EntityOwnership> owned = node.Owned;

        for (int i = 0; i < owned.Count; i++)
        {
            SubscribeMinionsRecursively(owned[i]);
        }
    }

    private void UnsubscribeMinionsRecursively(EntityOwnership root)
    {
        if (root == null || !trackedNodes.Remove(root)) return;

        root.OwnedChanged -= OnOwnedChanged;

        if (root != playerOwnership)
        {
            if (root.TryGetComponent(out DamageableEventListener damageableEventListener))
            {
                damageableEventListener.OnPostDealDamage.Unsubscribe(OnPostDealDamageMinion);
            }
        }

        IReadOnlyList<EntityOwnership> owned = root.Owned;

        for (int i = 0; i < owned.Count; i++)
        {
            UnsubscribeMinionsRecursively(owned[i]);
        }
    }

    private void OnOwnedChanged(EntityOwnership owned)
    {
        if (owned == null) return;

        if (owned.HasOwner(playerOwnership))
        {
            SubscribeMinionsRecursively(owned);
        }
        else
        {
            UnsubscribeMinionsRecursively(owned);
        }
    }
}