using UnityEngine;
using Zeke.Abilities;
using Zeke.Stats;

namespace Zeke.Items
{
    public class InjectorItem : Item
    {
        public override ItemData Data => data;
        private readonly InjectorItemData data;

        private readonly ItemHandler itemHandler;
        private readonly GameObject source;

        private StatFlatModifier chargeSpeedModifier;

        public InjectorItem(InjectorItemData data, ItemHandler itemHandler, GameObject source)
        {
            this.data = data;
            this.source = source;
            this.itemHandler = itemHandler;
        }

        public override void Initialize()
        {
            base.Initialize();

            if (source.TryGetComponent(out AbilityController abilityController))
            {
                Stat targetStat = abilityController.AbilityTypeSlots[data.AbilityType].RechargeSpeed;
                chargeSpeedModifier = new StatFlatModifier().Apply(targetStat);
            }
        }

        public override void OnRemoved()
        {
            chargeSpeedModifier?.Remove();
        }

        public override void OnStacksAdded(int amount) => UpdateModifiers();
        public override void OnStacksRemoved(int amount) => UpdateModifiers();

        private void UpdateModifiers()
        {
            chargeSpeedModifier?.UpdateValue(data.ExtraChargeSpeed.GetValue(stacks));
        }
    }
}