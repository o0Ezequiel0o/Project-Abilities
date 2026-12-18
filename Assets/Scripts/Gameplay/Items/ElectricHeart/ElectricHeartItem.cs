using UnityEngine;
using Zeke.DamageSystem;

namespace Zeke.Items
{
    public class ElectricHeartItem : Item
    {
        public override ItemData Data => data;
        private readonly ElectricHeartItemData data;

        private readonly ItemHandler itemHandler;
        private readonly GameObject source;

        private Damageable damageable;
        private float regenFlatModifier = 0f;

        private float timer = 0f;

        private bool hasRequiredComponents = false;

        public ElectricHeartItem(ElectricHeartItemData data, ItemHandler itemHandler, GameObject source)
        {
            this.data = data;
            this.source = source;
            this.itemHandler = itemHandler;
        }

        public override void Initialize()
        {
            hasRequiredComponents = source.TryGetComponent(out damageable);
        }

        public override void OnRemoved()
        {
            if (!hasRequiredComponents) return;
            damageable.Health.Regen.ApplyFlatModifier(-regenFlatModifier);
        }

        public override void OnUpdate()
        {
            if (!hasRequiredComponents) return;

            UpdateShieldRegen();
            UpdateRegenValue();
        }

        private void UpdateRegenValue()
        {
            HealthLayer shield = damageable.GetOrAddHealth(data.ShieldType);

            float healthShieldRatio = shield.Max.Value / damageable.Health.Max.Value;
            float healthRegen = data.HealthRegen.GetValue(stacks) * healthShieldRatio;

            if (shield.Current < shield.Max.Value)
            {
                healthRegen = 0f;
            }

            float oldFlatModifier = regenFlatModifier;
            regenFlatModifier = healthRegen;

            damageable.Health.Regen.ApplyFlatModifier(-oldFlatModifier, regenFlatModifier);
        }

        private void UpdateShieldRegen()
        {
            timer += Time.deltaTime;

            if (timer >= data.ShieldRegenInterval)
            {
                HealInfo healInfo = new HealInfo(data.ShieldRegen.GetValue(stacks), 0f, data.ShieldType);
                damageable.GiveHealing(healInfo, source, source);
                timer = 0f;
            }
        }
    }
}