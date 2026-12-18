using UnityEngine;
using Zeke.DamageSystem;
using Zeke.StatusEffects;

using static Zeke.DamageSystem.Damageable;

namespace Zeke.Items
{
    public class ThornsItem : Item
    {
        public override ItemData Data => data;
        private readonly ThornsItemData data;

        private readonly ItemHandler itemHandler;
        private readonly GameObject source;

        private float regenFlatModifier = 0;

        public ThornsItem(ThornsItemData data, ItemHandler itemHandler, GameObject source)
        {
            this.data = data;
            this.source = source;
            this.itemHandler = itemHandler;
        }

        public override void Initialize()
        {
            if (source.TryGetComponent(out Damageable damageable))
            {
                damageable.onTakenDamage.Subscribe(OnTakenDamage, data.ProcPriority);
            }
        }

        public override void OnRemoved()
        {
            if (source.TryGetComponent(out Damageable damageable))
            {
                damageable.onTakenDamage.Unsubscribe(OnTakenDamage);
                damageable.Health.Regen.ApplyFlatModifier(-regenFlatModifier);
            }
        }

        public override void OnStacksAdded(int amount)
        {
            if (source.TryGetComponent(out Damageable damageable))
            {
                UpdateHealthRegenValue(damageable);
            }
        }

        public override void OnStacksRemoved(int amount)
        {
            if (source.TryGetComponent(out Damageable damageable))
            {
                UpdateHealthRegenValue(damageable);
            }
        }

        private void OnTakenDamage(IDealtDamageEvent damageEvent)
        {
            if (damageEvent.SourceUser == null || damageEvent.SourceUser == source) return;

            if (damageEvent.SourceUser.TryGetComponent(out StatusEffectHandler statusEffectHandler))
            {
                statusEffectHandler.ApplyEffect(data.Effect, source, Mathf.FloorToInt(data.Stacks.GetValue(stacks)));
            }
        }

        private void UpdateHealthRegenValue(Damageable damageable)
        {
            float oldFlatModifier = regenFlatModifier;
            regenFlatModifier = data.ExtraHealthRegen.GetValue(stacks);
            damageable.Health.Regen.ApplyFlatModifier(-oldFlatModifier, regenFlatModifier);
        }
    }
}