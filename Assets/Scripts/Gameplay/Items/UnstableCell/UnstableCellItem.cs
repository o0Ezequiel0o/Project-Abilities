using System.Collections.Generic;
using UnityEngine;
using VContainer;
using Zeke.DamageSystem;
using Zeke.TeamSystem;
using static Zeke.DamageSystem.Damageable;

namespace Zeke.Items
{
    public class UnstableCellItem : Item
    {
        public override ItemData Data => data;
        private readonly UnstableCellItemData data;

        private readonly ItemHandler itemHandler;
        private readonly GameObject source;

        private float flatModifier = 0f;
        private float timer = 0f;
        
        private readonly List<Collider2D> hits = new List<Collider2D>();
        
        private TeamManager teamManager;

        public UnstableCellItem(UnstableCellItemData data, ItemHandler itemHandler, GameObject source)
        {
            this.data = data;
            this.source = source;
            this.itemHandler = itemHandler;
        }

        [Inject]
        public void Construct(TeamManager teamManager)
        {
            this.teamManager = teamManager;
        }

        public override void Initialize()
        {
            if (source.TryGetComponent(out Damageable damageable))
            {
                damageable.onTakenDamage.Subscribe(OnTakenDamage, data.ProcPriority);
            }
        }

        public override void OnRemoved()
        {
            if (source.TryGetComponent(out Damageable damageable))
            {
                damageable.onTakenDamage.Unsubscribe(OnTakenDamage);
            }
        }

        public override void OnStacksAdded(int amount)
        {
            UpdateShieldValue();
        }

        public override void OnStacksRemoved(int amount)
        {
            UpdateShieldValue();
        }

        public override void OnUpdate()
        {
            timer += Time.deltaTime;
        }

        private void UpdateShieldValue()
        {
            if (source.TryGetComponent(out Damageable damageable))
            {
                HealthLayer shield = damageable.GetOrAddHealth(data.ShieldType);

                float oldFlatModifier = flatModifier;
                flatModifier = data.ExtraShield.GetValue(stacks);

                shield.Max.ApplyFlatModifier(-oldFlatModifier);
                shield.Max.ApplyFlatModifier(flatModifier);
            }
        }

        private bool HasDestroyedShield(IReadOnlyList<DamageTakenInfo> damageTaken)
        {
            for (int i = 0; i < damageTaken.Count; i++)
            {
                if (damageTaken[i].health.Type == data.ShieldType && damageTaken[i].emptied)
                {
                    return true;
                }
            }

            return false;
        }

        private void OnTakenDamage(IDealtDamageEvent damageEvent)
        {
            if (timer < data.ExplosionCooldown.GetValue(stacks)) return;
            if (!HasDestroyedShield(damageEvent.GetDamageDealt())) return;

            ContactFilter2D contactFilter = new ContactFilter2D() { layerMask = data.HitLayers, useLayerMask = true };
            int count = Physics2D.OverlapCircle(source.transform.position, data.ExplosionRadius, contactFilter, hits);

            for (int i = 0; i < count; i++)
            {
                if (hits[i].gameObject == source) continue;
                if (teamManager.IsAlly(source, hits[i].gameObject)) continue;

                if (hits[i].TryGetComponent(out Physics physics))
                {
                    Vector2 direction = (hits[i].transform.position - source.transform.position).normalized;
                    physics.AddForce(data.ExplosionKnockback, direction);
                }
            }

            timer = 0f;
        }
    }
}