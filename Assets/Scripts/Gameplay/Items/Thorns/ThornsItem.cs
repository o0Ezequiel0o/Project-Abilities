using UnityEngine;
using Zeke.DamageSystem;
using Zeke.Stats;
using Zeke.StatusEffects;

namespace Zeke.Items
{
    public class ThornsItem : Item
    {
        public override ItemData Data => data;
        private readonly ThornsItemData data;

        private readonly ItemHandler itemHandler;
        private readonly GameObject source;

        private StatFlatModifier regenModifier;
        private Damageable damageable;

        public ThornsItem(ThornsItemData data, ItemHandler itemHandler, GameObject source)
        {
            this.data = data;
            this.source = source;
            this.itemHandler = itemHandler;
        }

        public override void Initialize()
        {
            base.Initialize();

            if (!source.TryGetComponent(out damageable)) return;

            damageable.onTakenDamage.Subscribe(OnTakenDamage, data.ProcPriority);
            regenModifier = new StatFlatModifier().Apply(damageable.Health.Regen);
        }

        public override void OnRemoved()
        {
            if (damageable == null) return;

            damageable.onTakenDamage.Unsubscribe(OnTakenDamage);
            regenModifier?.Remove();
        }

        public override void OnStacksAdded(int amount) => UpdateModifiers();
        public override void OnStacksRemoved(int amount) => UpdateModifiers();

        private void OnTakenDamage(Damageable.IDealtDamageEvent damageEvent)
        {
            if (damageEvent.SourceUser == null || damageEvent.SourceUser == source) return;

            if (damageEvent.SourceUser.TryGetComponent(out StatusEffectHandler statusEffectHandler))
            {
                statusEffectHandler.ApplyEffect(data.Effect, source, Mathf.FloorToInt(data.Stacks.GetValue(stacks)));
            }
        }

        private void UpdateModifiers()
        {
            regenModifier?.UpdateValue(data.ExtraHealthRegen.GetValue(stacks));
        }
    }
}