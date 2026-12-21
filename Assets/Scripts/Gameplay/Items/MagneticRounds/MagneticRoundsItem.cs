using UnityEngine;
using Zeke.DamageSystem;

namespace Zeke.Items
{
    public class MagneticRoundsItem : Item
    {
        public override ItemData Data => data;
        private readonly MagneticRoundsItemData data;

        private readonly GameObject source;

        public MagneticRoundsItem(MagneticRoundsItemData data, GameObject source)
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

        private void OnPreDealDamage(IDealDamageEvent damageEvent)
        {
            if (damageEvent.Receiver.gameObject == source) return;

            if (damageEvent.Receiver.TryGetHealthLayer(data.ShieldType, out HealthLayer shield) && shield.Current > 0)
            {
                damageEvent.Multiplier.Multiply(data.DamageMultiplier.GetValue(stacks));
            }
        }
    }
}