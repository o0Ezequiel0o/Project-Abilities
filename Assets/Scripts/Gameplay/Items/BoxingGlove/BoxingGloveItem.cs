using UnityEngine;
using Zeke.DamageSystem;

namespace Zeke.Items
{
    public class BoxingGloveItem : Item
    {
        public override ItemData Data => data;
        private readonly BoxingGloveItemData data;

        private readonly ItemHandler itemHandler;
        private readonly GameObject source;

        public BoxingGloveItem(BoxingGloveItemData data, ItemHandler itemHandler, GameObject source)
        {
            this.data = data;
            this.source = source;
            this.itemHandler = itemHandler;
        }

        public override void Initialize()
        {
            if (source.TryGetComponent(out DamageableEventListener eventListener))
            {
                eventListener.OnHit.Subscribe(OnHit, data.ProcPriority);
            }
        }

        public override void OnRemoved()
        {
            if (source.TryGetComponent(out DamageableEventListener eventListener))
            {
                eventListener.OnHit.Unsubscribe(OnHit);
            }
        }

        private void OnHit(Damageable.IHitDamageEvent damageEvent)
        {
            if (damageEvent.Receiver.gameObject == source) return;

            if (damageEvent.Receiver.TryGetComponent(out Physics physics))
            {
                float damageRatio = damageEvent.BaseDamage / damageEvent.Receiver.MaxCombinedHealth;
                physics.AddForce(damageEvent.Direction * (data.Knockback.GetValue(stacks) * damageRatio));
            }
        }
    }
}