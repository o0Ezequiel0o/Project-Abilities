using UnityEngine;
using Zeke.DamageSystem;

namespace Zeke.Items
{
    public class BloodthirstyDaggerItem : Item
    {
        public override ItemData Data => data;
        private readonly BloodthirstyDaggerItemData data;

        private readonly GameObject source;

        public BloodthirstyDaggerItem(BloodthirstyDaggerItemData data, GameObject source)
        {
            this.data = data;
            this.source = source;
        }

        public override void Initialize()
        {
            if (source.TryGetComponent(out DamageableEventListener eventListener))
            {
                eventListener.OnPreDealDamage.Subscribe(OnPreDealDamage, data.ProcPriority);
            }
        }

        public override void OnRemoved()
        {
            if (source.TryGetComponent(out DamageableEventListener eventListener))
            {
                eventListener.OnPreDealDamage.Unsubscribe(OnPreDealDamage);
            }
        }

        private void OnPreDealDamage(IPreDealDamageEvent damageEvent)
        {
            if (damageEvent.Receiver == null || damageEvent.Receiver.gameObject == source) return;

            float healthRatio = damageEvent.Receiver.CurrentHealth / damageEvent.Receiver.Health.Max.Value;

            if (healthRatio <= data.HealthRatioRequired)
            {
                damageEvent.Multiplier.Multiply(data.DamageMultiplier.GetValue(stacks));
            }
        }
    }
}