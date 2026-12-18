using UnityEngine;
using Zeke.DamageSystem;

namespace Zeke.Items
{
    public class RiotShieldItem : Item
    {
        public override ItemData Data => data;
        private readonly RiotShieldItemData data;

        private readonly ItemHandler itemHandler;
        private readonly GameObject source;

        private float regenFlatModifier = 0;
        private float shieldFlatModifier = 0;

        public RiotShieldItem(RiotShieldItemData data, ItemHandler itemHandler, GameObject source)
        {
            this.data = data;
            this.source = source;
            this.itemHandler = itemHandler;
        }

        public override void OnStacksAdded(int amount)
        {
            if (source.TryGetComponent(out Damageable damageable))
            {
                HealthLayer shield = damageable.GetOrAddHealth(data.ShieldType);
                UpdateShieldRegenValue(shield);
                UpdateShieldValue(shield);
            }
        }

        public override void OnStacksRemoved(int amount)
        {
            if (source.TryGetComponent(out Damageable damageable))
            {
                HealthLayer shield = damageable.GetOrAddHealth(data.ShieldType);
                UpdateShieldRegenValue(shield);
                UpdateShieldValue(shield);
            }
        }

        private void UpdateShieldRegenValue(HealthLayer shield)
        {
            float oldFlatModifier = regenFlatModifier;
            regenFlatModifier = data.ExtraShieldRegen.GetValue(stacks);
            shield.Regen.ApplyFlatModifier(-oldFlatModifier, regenFlatModifier);
        }

        private void UpdateShieldValue(HealthLayer shield)
        {
            float oldFlatModifier = shieldFlatModifier;
            shieldFlatModifier = data.ExtraShield.GetValue(stacks);
            shield.Max.ApplyFlatModifier(-oldFlatModifier, shieldFlatModifier);
        }
    }
}