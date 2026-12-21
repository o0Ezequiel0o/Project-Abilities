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
            if (damageEvent.Receiver == null || damageEvent.Receiver.gameObject == source) return;

            if (Vector3.Distance(source.transform.position, damageEvent.Receiver.transform.position) <= data.MinDistance)
            {
                damageEvent.Multiplier.Multiply(data.DamageMult.GetValue(stacks));
            }
        }
    }
}