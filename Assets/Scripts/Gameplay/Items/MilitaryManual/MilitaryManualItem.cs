using UnityEngine;
using Zeke.Abilities;
using Zeke.DamageSystem;
using Zeke.Stats;

namespace Zeke.Items
{
    public class MilitaryManualItem : Item
    {
        public override ItemData Data => data;
        private readonly MilitaryManualItemData data;

        private readonly ItemHandler itemHandler;
        private readonly GameObject source;

        private StatFlatModifier chargeSpeedModifier;
        private DamageableEventListener eventListener;

        public MilitaryManualItem(MilitaryManualItemData data, ItemHandler itemHandler, GameObject source)
        {
            this.data = data;
            this.source = source;
            this.itemHandler = itemHandler;
        }

        public override void Initialize()
        {
            if (source.TryGetComponent(out eventListener))
            {
                eventListener.OnDealDamage.Subscribe(OnDealDamage, data.ProcPriority);
            }

            if (source.TryGetComponent(out AbilityController abilityController))
            {
                Stat targetStat = abilityController.AbilityTypeSlots[data.AbilityType].RechargeSpeed;
                chargeSpeedModifier = new StatFlatModifier().Apply(targetStat);
            }
        }

        public override void OnRemoved()
        {
            if (eventListener != null)
            {
                eventListener.OnDealDamage.Unsubscribe(OnDealDamage);
            }

            chargeSpeedModifier?.Remove();
        }

        public override void OnStacksAdded(int amount) => UpdateModifiers();
        public override void OnStacksRemoved(int amount) => UpdateModifiers();

        private void UpdateModifiers()
        {
            chargeSpeedModifier?.UpdateValue(data.ExtraChargeSpeed.GetValue(stacks));
        }

        private void OnDealDamage(Damageable.IDealDamageEvent damageEvent)
        {
            if (damageEvent.Receiver.gameObject == source) return;
            damageEvent.Multiplier.ApplyFlatModifier(data.FlatMultDamage.GetValue(stacks));
        }
    }
}