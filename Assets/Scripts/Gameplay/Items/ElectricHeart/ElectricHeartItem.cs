using UnityEngine;
using Zeke.DamageSystem;
using Zeke.Stats;
using Zeke.Tags;

namespace Zeke.Items
{
    public class ElectricHeartItem : Item
    {
        public override ItemData Data => data;
        private readonly ElectricHeartItemData data;

        private readonly GameObject source;

        private Damageable damageable;

        private StatFlatModifier healthRegenModifier;
        private HealthLayer shield;

        private bool hasComponents = false;
        private float timer = 0f;

        public ElectricHeartItem(ElectricHeartItemData data, GameObject source)
        {
            this.data = data;
            this.source = source;
        }

        public override void Initialize()
        {
            base.Initialize();

            hasComponents = source.TryGetComponent(out damageable);

            if (hasComponents)
            {
                shield = damageable.GetOrAddLayer(data.ShieldType);
                healthRegenModifier = new StatFlatModifier(StatLayer.Derived).Apply(damageable.Health.Regen);
            }
        }

        public override void OnRemoved()
        {
            healthRegenModifier?.Remove();
        }

        public override void OnUpdate()
        {
            if (hasComponents)
            {
                UpdateShieldRegen();
                UpdateUnconditionalShieldRegen();
            }
        }

        private void UpdateShieldRegen()
        {
            float maxShield = shield.Max.ValueWithoutDerived;
            float maxHealth = damageable.Health.Max.ValueWithoutDerived;
            float healthRegen = 0f;

            if (maxShield > 0f && maxHealth > 0f && shield.Current >= maxShield)
            {
                float healthShieldRatio = maxShield / maxHealth;
                healthRegen = data.HealthRegen.GetValue(stacks) * healthShieldRatio;
            }

            healthRegenModifier?.UpdateValue(healthRegen);
        }

        private void UpdateUnconditionalShieldRegen()
        {
            timer += Time.deltaTime;

            if (timer >= data.ShieldRegenInterval)
            {
                HealInfo healInfo = new HealInfo(data.ShieldRegen.GetValue(stacks), 0f, data.ShieldType);
                damageable.GiveHealing(healInfo, new DamageableEventSource(source, source, Tag.None));
                timer = 0f;
            }
        }
    }
}