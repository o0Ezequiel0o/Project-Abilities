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

        private readonly GameObject source;

        private StatFlatModifier chargeSpeedModifier;
        private DamageableEventListener eventListener;

        public MilitaryManualItem(MilitaryManualItemData data, GameObject source)
        {
            this.data = data;
            this.source = source;
        }

        public override void Initialize()
        {
            if (source.TryGetComponent(out eventListener))
            {
                eventListener.OnPreDealDamage.Subscribe(OnPreDealDamage, data.ProcPriority);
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
                eventListener.OnPreDealDamage.Unsubscribe(OnPreDealDamage);
            }

            chargeSpeedModifier?.Remove();
        }

        public override void OnStacksAdded(int amount) => UpdateModifiers();
        public override void OnStacksRemoved(int amount) => UpdateModifiers();

        private void UpdateModifiers()
        {
            chargeSpeedModifier?.UpdateValue(data.ExtraChargeSpeed.GetValue(stacks));
        }

        private void OnPreDealDamage(IPreDealDamageEvent damageEvent)
        {
            if (damageEvent.Receiver.gameObject == source) return;
            damageEvent.Multiplier.ApplyFlatModifier(data.FlatMultDamage.GetValue(stacks));
        }
    }
}