using UnityEngine;
using Zeke.DamageSystem;
using Zeke.Stats;

namespace Zeke.Items
{
    public class GreenCrystalItem : Item
    {
        public override ItemData Data => data;
        private readonly GreenCrystalItemData data;

        private readonly GameObject source;

        private StatFlatModifier healthModifier;

        public GreenCrystalItem(GreenCrystalItemData data, GameObject source)
        {
            this.data = data;
            this.source = source;
        }

        public override void Initialize()
        {
            base.Initialize();

            if (source.TryGetComponent(out Damageable damageable))
            {
                healthModifier = new StatFlatModifier().Apply(damageable.Health.Max);
            }
        }

        public override void OnRemoved()
        {
            healthModifier?.Remove();
        }

        public override void OnStacksAdded(int amount) => UpdateModifiers();
        public override void OnStacksRemoved(int amount) => UpdateModifiers();

        private void UpdateModifiers()
        {
            healthModifier?.UpdateValue(data.ExtraHealth.GetValue(stacks));
        }
    }
}