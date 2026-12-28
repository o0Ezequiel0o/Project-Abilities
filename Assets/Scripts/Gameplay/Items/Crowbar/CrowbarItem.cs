using UnityEngine;
using Zeke.DamageSystem;

namespace Zeke.Items
{
    public class CrowbarItem : Item
    {
        public override ItemData Data => data;
        private readonly CrowbarItemData data;

        private readonly GameObject source;

        public CrowbarItem(CrowbarItemData data, GameObject source)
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

            if (damageEvent.Receiver.TryGetComponent(out Damageable damageable))
            {
                float healthRatio = damageable.CurrentHealth / damageable.Health.Max.Value;

                if (healthRatio >= data.HealthThreshold)
                {
                    damageEvent.Multiplier.Multiply(data.DamageMult.GetValue(stacks));
                }
            }
        }
    }
}