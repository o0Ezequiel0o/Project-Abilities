using UnityEngine;
using Zeke.DamageSystem;

namespace Zeke.Items
{
    public class BloodthirstyDaggerItem : Item
    {
        public override ItemData Data => data;
        private readonly BloodthirstyDaggerItemData data;

        private readonly ItemHandler itemHandler;
        private readonly GameObject source;

        public BloodthirstyDaggerItem(BloodthirstyDaggerItemData data, ItemHandler itemHandler, GameObject source)
        {
            this.data = data;
            this.source = source;
            this.itemHandler = itemHandler;
        }

        public override void Initialize()
        {
            if (source.TryGetComponent(out DamageableEventListener eventListener))
            {
                eventListener.OnDealDamage.Subscribe(OnDealDamage, data.ProcPriority);
            }
        }

        public override void OnRemoved()
        {
            if (source.TryGetComponent(out DamageableEventListener eventListener))
            {
                eventListener.OnDealDamage.Unsubscribe(OnDealDamage);
            }
        }

        private void OnDealDamage(Damageable.IDealDamageEvent damageEvent)
        {
            if (damageEvent.Receiver != null && damageEvent.Receiver.gameObject == source) return;

            float healthRatio = damageEvent.Receiver.CurrentHealth / damageEvent.Receiver.Health.Max.Value;

            if (healthRatio <= data.HealthRatioRequired)
            {
                damageEvent.Multiplier.Multiply(data.DamageMultiplier.GetValue(stacks));
            }
        }
    }
}