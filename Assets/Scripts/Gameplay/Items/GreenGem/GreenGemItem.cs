using UnityEngine;
using Zeke.DamageSystem;
using Zeke.Stats;

namespace Zeke.Items
{
    public class GreenGemItem : Item
    {
        public override ItemData Data => data;
        private readonly GreenGemItemData data;

        private readonly ItemHandler itemHandler;
        private readonly GameObject source;

        private StatFlatModifier regenModifier;
        private StatFlatModifier healthModifier;

        public GreenGemItem(GreenGemItemData data, ItemHandler itemHandler, GameObject source)
        {
            this.data = data;
            this.source = source;
            this.itemHandler = itemHandler;
        }

        public override void Initialize()
        {
            base.Initialize();

            if (source.TryGetComponent(out Damageable damageable))
            {
                regenModifier = new StatFlatModifier().Apply(damageable.Health.Regen);
                healthModifier = new StatFlatModifier().Apply(damageable.Health.Max);
            }
        }

        public override void OnRemoved()
        {
            regenModifier?.Remove();
            healthModifier?.Remove();
        }

        public override void OnStacksAdded(int amount) => UpdateModifiers();
        public override void OnStacksRemoved(int amount) => UpdateModifiers();

        private void UpdateModifiers()
        {
            regenModifier?.UpdateValue(data.ExtraHealthRegen.GetValue(stacks));
            healthModifier?.UpdateValue(data.ExtraHealth.GetValue(stacks));
        }
    }
}