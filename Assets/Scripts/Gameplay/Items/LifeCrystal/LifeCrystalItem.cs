using UnityEngine;
using Zeke.DamageSystem;

namespace Zeke.Items
{
    public class LifeCrystalItem : Item
    {
        public override ItemData Data => data;
        private readonly LifeCrystalItemData data;

        private readonly ItemHandler itemHandler;
        private readonly GameObject source;

        private float regenFlatModifier = 0;
        private float healthFlatModifier = 0;

        public LifeCrystalItem(LifeCrystalItemData data, ItemHandler itemHandler, GameObject source)
        {
            this.data = data;
            this.source = source;
            this.itemHandler = itemHandler;
        }

        public override void OnStacksAdded(int amount)
        {
            if (source.TryGetComponent(out Damageable damageable))
            {
                UpdateHealthRegenValue(damageable);
                UpdateHealthValue(damageable);
            }
        }

        public override void OnStacksRemoved(int amount)
        {
            if (source.TryGetComponent(out Damageable damageable))
            {
                UpdateHealthRegenValue(damageable);
                UpdateHealthValue(damageable);
            }
        }

        private void UpdateHealthRegenValue(Damageable damageable)
        {
            float oldFlatModifier = regenFlatModifier;
            regenFlatModifier = data.ExtraHealthRegen.GetValue(stacks);
            damageable.Health.Regen.ApplyFlatModifier(-oldFlatModifier, regenFlatModifier);
        }

        private void UpdateHealthValue(Damageable damageable)
        {
            float oldFlatModifier = healthFlatModifier;
            healthFlatModifier = data.ExtraHealth.GetValue(stacks);
            damageable.Health.Max.ApplyFlatModifier(-oldFlatModifier, healthFlatModifier);
        }
    }
}