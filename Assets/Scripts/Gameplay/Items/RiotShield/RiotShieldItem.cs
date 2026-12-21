using UnityEngine;
using Zeke.DamageSystem;
using Zeke.Stats;

namespace Zeke.Items
{
    public class RiotShieldItem : Item
    {
        public override ItemData Data => data;
        private readonly RiotShieldItemData data;

        private readonly ItemHandler itemHandler;
        private readonly GameObject source;

        private StatFlatModifier shieldRegenModifier;
        private StatFlatModifier shieldModifier;

        public RiotShieldItem(RiotShieldItemData data, ItemHandler itemHandler, GameObject source)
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
                HealthLayer shield = damageable.GetOrAddHealth(data.ShieldType);
                shieldRegenModifier = new StatFlatModifier().Apply(shield.Regen);
                shieldModifier = new StatFlatModifier().Apply(shield.Max);
            }
        }

        public override void OnStacksAdded(int amount) => UpdateModifiers();
        public override void OnStacksRemoved(int amount) => UpdateModifiers();

        private void UpdateModifiers()
        {
            shieldRegenModifier?.UpdateValue(data.ExtraShieldRegen.GetValue(stacks));
            shieldModifier?.UpdateValue(data.ExtraShield.GetValue(stacks));
        }
    }
}