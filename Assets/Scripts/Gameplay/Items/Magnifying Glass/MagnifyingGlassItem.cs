using UnityEngine;
using Zeke.DamageSystem;

namespace Zeke.Items
{
    public class MagnifyingGlassItem : Item
    {
        public override ItemData Data => data;
        private readonly MagnifyingGlassItemData data;

        private readonly GameObject source;

        public MagnifyingGlassItem(MagnifyingGlassItemData data, GameObject source)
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

            if (Vector3.Distance(source.transform.position, damageEvent.Receiver.transform.position) <= data.MinDistance)
            {
                damageEvent.Multiplier.Multiply(data.DamageMult.GetValue(stacks));
            }
        }
    }
}