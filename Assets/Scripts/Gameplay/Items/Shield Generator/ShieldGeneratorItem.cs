using UnityEngine;
using Zeke.DamageSystem;
using Zeke.Stats;

namespace Zeke.Items
{
    public class ShieldGeneratorItem : Item
    {
        public override ItemData Data => data;
        private readonly ShieldGeneratorItemData data;

        private readonly GameObject source;

        private StatFlatModifier shieldRegenModifier;

        public ShieldGeneratorItem(ShieldGeneratorItemData data, GameObject source)
        {
            this.data = data;
            this.source = source;
        }

        public override void Initialize()
        {
            base.Initialize();

            if (source.TryGetComponent(out Damageable damageable))
            {
                HealthLayer shield = damageable.GetOrAddHealthLayer(data.ShieldType);
                shieldRegenModifier = new StatFlatModifier().Apply(shield.Regen);
            }
        }

        public override void OnRemoved()
        {
            shieldRegenModifier?.Remove();
        }

        public override void OnStacksAdded(int amount) => UpdateModifiers();
        public override void OnStacksRemoved(int amount) => UpdateModifiers();

        private void UpdateModifiers()
        {
            shieldRegenModifier?.UpdateValue(data.ExtraShieldRegen.GetValue(stacks));
        }
    }
}