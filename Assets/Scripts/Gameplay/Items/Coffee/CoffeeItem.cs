using UnityEngine;
using Zeke.Abilities;
using Zeke.Entities;
using Zeke.Stats;

namespace Zeke.Items
{
    public class CoffeeItem : Item
    {
        public override ItemData Data => data;
        private readonly CoffeeItemData data;

        private readonly GameObject source;

        private StatFlatModifier chargeSpeedModifier;
        private StatFlatModifier moveSpeedModifier;

        public CoffeeItem(CoffeeItemData data, GameObject source)
        {
            this.data = data;
            this.source = source;
        }

        public override void Initialize()
        {
            base.Initialize();

            if (source.TryGetComponent(out AbilityController abilityController))
            {
                Stat targetStat = abilityController.AbilityTypeSlots[data.AbilityType].RechargeSpeed;
                chargeSpeedModifier = new StatFlatModifier().Apply(targetStat);
            }

            if (source.TryGetComponent(out EntityMove entityMove))
            {
                moveSpeedModifier = new StatFlatModifier().Apply(entityMove.MoveSpeed);
            }
        }

        public override void OnRemoved()
        {
            chargeSpeedModifier?.Remove();
            moveSpeedModifier?.Remove();
        }

        public override void OnStacksAdded(int amount) => UpdateModifiers();
        public override void OnStacksRemoved(int amount) => UpdateModifiers();

        private void UpdateModifiers()
        {
            chargeSpeedModifier?.UpdateValue(data.ExtraChargeSpeed.GetValue(stacks));
            moveSpeedModifier?.UpdateValue(data.ExtraMoveSpeed.GetValue(stacks));
        }
    }
}