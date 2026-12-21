using UnityEngine;
using Zeke.DamageSystem;
using Zeke.StatusEffects;

namespace Zeke.Items
{
    public class JazzVinylItem : Item
    {
        public override ItemData Data => data;
        private readonly JazzVinylItemData data;

        private readonly GameObject source;

        private ItemHandler itemHandler;

        public JazzVinylItem(JazzVinylItemData data, GameObject source)
        {
            this.data = data;
            this.source = source;
        }

        public override void Initialize()
        {
            itemHandler = source.GetComponent<ItemHandler>();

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
            if (!RollProc(data.ProcChance.GetValue(stacks), damageEvent.ProcCoefficient, itemHandler.Luck.ValueInt)) return;
            if (damageEvent.Receiver == null || damageEvent.Receiver.gameObject == source) return;

            if (damageEvent.Receiver.TryGetComponent(out StatusEffectHandler statusEffectHandler))
            {
                statusEffectHandler.ApplyEffect(data.StatusEffect, source);
            }
        }
    }
}