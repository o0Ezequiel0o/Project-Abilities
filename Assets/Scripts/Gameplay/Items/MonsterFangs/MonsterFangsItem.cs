using UnityEngine;
using Zeke.DamageSystem;
using Zeke.Stats;

namespace Zeke.Items
{
    public class MonsterFangsItem : Item
    {
        public override ItemData Data => data;
        private readonly MonsterFangsItemData data;

        private readonly ItemHandler itemHandler;
        private readonly GameObject source;

        private DamageableEventListener eventListener;

        private StatFlatModifier healthModifier;
        private int effectStacks = 0;

        public MonsterFangsItem(MonsterFangsItemData data, ItemHandler itemHandler, GameObject source)
        {
            this.data = data;
            this.source = source;
            this.itemHandler = itemHandler;
        }

        public override void Initialize()
        {
            base.Initialize();

            if (!source.TryGetComponent(out Damageable damageable)) return;
            if (!source.TryGetComponent(out eventListener)) return;

            healthModifier = new StatFlatModifier().Apply(damageable.Health.Max);
            eventListener.OnKill.Subscribe(OnKill, data.ProcPriority);
        }

        public override void OnRemoved()
        {
            if (eventListener != null)
            {
                eventListener.OnKill.Unsubscribe(OnKill);
            }

            healthModifier?.Remove();
        }

        public override void OnStacksAdded(int amount) => UpdateModifier();
        public override void OnStacksRemoved(int amount) => UpdateModifier();

        private void OnKill(Damageable.IKillEvent damageEvent)
        {
            if (damageEvent.Receiver != null && damageEvent.Receiver == source) return;
            if (effectStacks >= data.MaxStacks.GetValue(stacks)) return;            

            effectStacks += 1;
            UpdateModifier();
        }

        private void UpdateModifier()
        {
            effectStacks = Mathf.Min(effectStacks, Mathf.FloorToInt(data.MaxStacks.GetValue(stacks)));
            healthModifier?.UpdateValue(data.ExtraHealth.GetValue(stacks) * effectStacks);
        }
    }
}