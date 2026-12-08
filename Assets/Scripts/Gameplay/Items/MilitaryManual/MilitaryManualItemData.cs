using UnityEngine;
using Zeke.Abilities;
using Zeke.Abilities.Localization;
using Zeke.Stats;

namespace Zeke.Items
{
    [CreateAssetMenu(fileName = "Military Manual", menuName = "ScriptableObjects/Items/Items/MilitaryManual", order = 1)]
    public class MilitaryManualItemData : ItemData
    {
        [field: Space]

        [field: SerializeField] public AbilityType AbilityType { get; private set; }
        [field: SerializeReferenceDropdown, SerializeReference] public IStackStat ExtraChargeSpeed { get; private set; }
        [field: SerializeReferenceDropdown, SerializeReference] public IStackStat FlatMultDamage { get; private set; }

        public override string GetLocalizedDescription
        {
            get
            {
                return LocalizedDescription.GetLocalizedString(new
                {
                    abilityType = AbilityType.GetLocalizedName(),
                    extraChargeSpeed = ExtraChargeSpeed.GetValue(1),
                    flatMultDamage = FlatMultDamage.GetValue(1),
                    extraChargeSpeedPerStack = ExtraChargeSpeed.Increase,
                    flatMultDamagePerStack = FlatMultDamage.Increase
                });
            }
        }

        public override Item CreateItem(ItemHandler itemHandler, GameObject source)
        {
            return new MilitaryManualItem(this, itemHandler, source);
        }

        protected override string GenerateDetailedStatDescription(int stacks)
        {
            return $"<style=\"Scaled Stat\">+{ExtraChargeSpeed.GetValue(stacks) * 100f:0.##}%</style> recharge speed | " +
                $"<style=\"Scaled Stat\">{FlatMultDamage.GetValue(stacks) * 100f:0.##}%</style> flat damage multiplier.";
        }
    }
}