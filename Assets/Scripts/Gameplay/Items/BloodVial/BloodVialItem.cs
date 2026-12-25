using UnityEngine;
using Zeke.DamageSystem;
using Zeke.Stats;

using static Zeke.DamageSystem.Damageable;

namespace Zeke.Items
{
    public class BloodVialItem : Item
    {
        public override ItemData Data => data;
        private readonly BloodVialItemData data;

        private readonly GameObject source;

        private Damageable damageable;

        private readonly StatMultiplier multiplier = new StatMultiplier(1f);

        private float timer = 0f;

        private bool hasRequiredComponents = false;

        public BloodVialItem(BloodVialItemData data, GameObject source)
        {
            this.data = data;
            this.source = source;
        }

        public override void Initialize()
        {
            hasRequiredComponents = source.TryGetComponent(out damageable);

            if (hasRequiredComponents)
            {
                damageable.onPostTakeDamage.Subscribe(OnTakenDamage, data.ProcPriority);
                damageable.HealingReceivedMultiplier.AddMultiplier(multiplier);
            }
        }

        public override void OnRemoved()
        {
            if (hasRequiredComponents)
            {
                damageable.onPostTakeDamage.Unsubscribe(OnTakenDamage);
                damageable.HealingReceivedMultiplier.RemoveMultiplier(multiplier);
            }
        }

        public override void OnUpdate()
        {
            if (!hasRequiredComponents) return;

            timer += Time.deltaTime;

            if (timer > data.Cooldown)
            {
                HealInfo heal = new HealInfo(data.Healing.GetValue(stacks), data.ProcCoefficient, data.HealthType);
                damageable.GiveHealing(heal, new DamageableEventSource(source, source));

                timer = 0f;
            }
        }

        private void OnTakenDamage(IDealtDamageEvent damageEvent)
        {
            float missingHealthRatio = 1f - (damageable.CurrentHealth / damageable.Health.Max.Value);
            int effectStacks = Mathf.FloorToInt(missingHealthRatio / data.MissingHealthRatioForStack);

            multiplier.UpdateMultiplier(1f + (data.HealReceivedExtraMultPerStack.GetValue(stacks) * effectStacks));
        }
    }
}