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

        private readonly GameObject source;

        private StatFlatModifier regenModifier;
        private Damageable damageable;

        public ThornsItem(ThornsItemData data, GameObject source)
        {
            this.data = data;
            this.source = source;
        }

        public override void Initialize()
        {
            base.Initialize();

            if (!source.TryGetComponent(out damageable)) return;

            damageable.onPostTakeDamage.Subscribe(OnTakenDamage, data.ProcPriority);
            regenModifier = new StatFlatModifier().Apply(damageable.Health.Regen);
        }

        public override void OnRemoved()
        {
            if (damageable == null) return;

            damageable.onPostTakeDamage.Unsubscribe(OnTakenDamage);
            regenModifier?.Remove();
        }

        public override void OnStacksAdded(int amount) => UpdateModifiers();
        public override void OnStacksRemoved(int amount) => UpdateModifiers();

        private void OnTakenDamage(IPostDealDamageEvent damageEvent)
        {
            if (damageEvent.Source.dealer == null || damageEvent.Source.dealer == source) return;

            if (damageEvent.Source.dealer.TryGetComponent(out StatusEffectHandler statusEffectHandler))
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