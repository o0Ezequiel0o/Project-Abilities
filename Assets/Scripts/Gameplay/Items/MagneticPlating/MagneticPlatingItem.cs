using UnityEngine;
using Zeke.DamageSystem;
using Zeke.Stats;

namespace Zeke.Items
{
    public class MagneticPlatingItem : Item
    {
        public override ItemData Data => data;
        private readonly MagneticPlatingItemData data;

        private readonly ItemHandler itemHandler;
        private readonly GameObject source;

        private Damageable damageable;

        private StatFlatModifier shieldModifier;
        private StatFlatModifier armorModifier;

        private HealthLayer shield;

        public MagneticPlatingItem(MagneticPlatingItemData data, ItemHandler itemHandler, GameObject source)
        {
            this.data = data;
            this.source = source;
            this.itemHandler = itemHandler;
        }

        public override void Initialize()
        {
            base.Initialize();

            if (source.TryGetComponent(out damageable))
            {
                shield = damageable.GetOrAddHealth(data.ShieldType);
                shieldModifier = new StatFlatModifier().Apply(shield.Max);
                armorModifier = new StatFlatModifier();
            }
        }

        public override void OnRemoved()
        {
            shieldModifier?.Remove();
            armorModifier?.Remove();
        }

        public override void OnStacksAdded(int amount)
        {
            shieldModifier?.UpdateValue(data.ExtraShield.GetValue(stacks));
            UpdateArmorBuff();
        }

        public override void OnStacksRemoved(int amount)
        {
            shieldModifier?.UpdateValue(data.ExtraShield.GetValue(stacks));
            UpdateArmorBuff();
        }

        public override void OnUpdate()
        {
            if (damageable == null || shield == null || shield.Max.Value <= 0f)
            {
                armorModifier?.Remove();
                return;
            }

            float shieldRatio = shield.Current / shield.Max.Value;
            bool shouldApply = shieldRatio > data.ShieldRatioRequired;

            if (shouldApply && !armorModifier.IsApplied)
            {
                armorModifier.Apply(damageable.Armor);
            }
            else if (!shouldApply && armorModifier.IsApplied)
            {
                armorModifier.Remove();
            }
        }

        private void UpdateArmorBuff()
        {
            armorModifier?.UpdateValue(data.ExtraArmor.GetValue(stacks));
        }
    }
}