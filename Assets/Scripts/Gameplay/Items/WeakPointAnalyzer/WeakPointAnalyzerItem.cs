using UnityEngine;
using Zeke.DamageSystem;

namespace Zeke.Items
{
    public class WeakPointAnalyzerItem : Item
    {
        public override ItemData Data => data;
        private readonly WeakPointAnalyzerItemData data;

        private readonly GameObject source;

        private ItemHandler itemHandler;

        public WeakPointAnalyzerItem(WeakPointAnalyzerItemData data, GameObject source)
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
            if (!RollProc(data.Chance.GetValue(stacks), damageEvent.ProcCoefficient, itemHandler.Luck.ValueInt)) return;
            if (damageEvent.Receiver == null || damageEvent.Receiver.gameObject == source) return;

            damageEvent.Multiplier.Multiply(data.DamageMultiplier);
        }
    }
}