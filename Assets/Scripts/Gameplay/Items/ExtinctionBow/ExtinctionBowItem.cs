using UnityEngine;
using Zeke.DamageSystem;
using Zeke.Entities;

namespace Zeke.Items
{
    public class ExtinctionBowItem : Item
    {
        public override ItemData Data => data;
        private readonly ExtinctionBowItemData data;

        private readonly GameObject source;

        public ExtinctionBowItem(ExtinctionBowItemData data, GameObject source)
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

            if (damageEvent.Receiver.gameObject.TryGetComponent(out EntityTypeIdentifier entityTypeIdentifier))
            {
                if (data.Types.Contains(entityTypeIdentifier.Type))
                {
                    damageEvent.Multiplier.Multiply(data.DamageMultiplier.GetValue(stacks));
                }
            }
        }
    }
}