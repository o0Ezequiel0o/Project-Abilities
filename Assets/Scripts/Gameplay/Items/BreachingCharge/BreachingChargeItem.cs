using UnityEngine;
using Zeke.DamageSystem;

namespace Zeke.Items
{
    public class BreachingChargeItem : Item
    {
        public override ItemData Data => data;

        public readonly GameObject source;
        public readonly BreachingChargeItemData data;

        private DamageableEventListener damageListener;

        public BreachingChargeItem(GameObject source, BreachingChargeItemData data)
        {
            this.source = source;
            this.data = data;
        }

        public override void Initialize()
        {
            base.Initialize();

            if (source.TryGetComponent(out damageListener))
            {
                damageListener.OnPreDealDamage.Subscribe(OnPreDealDamage, data.ProcPriority);
            }
        }

        public override void OnRemoved()
        {
            if (damageListener != null)
            {
                damageListener.OnPreDealDamage.Unsubscribe(OnPreDealDamage);
            }
        }

        private void OnPreDealDamage(IPreDamageEvent damageEvent)
        {
            Damageable receiver = damageEvent.Receiver;

            if (receiver == null || receiver.gameObject == source) return;

            float maxHealth = receiver.MaxCombinedHealth;
            float damage = damageEvent.Damage;

            float damageRatio = maxHealth > 0f ?
                damage / receiver.MaxCombinedHealth 
                : 0f;

            if (damageRatio >= data.RatioRequired)
            {
                damageEvent.Multiplier.Multiply(data.DamageMultiplier.GetValue(stacks));
            }
        }
    }
}