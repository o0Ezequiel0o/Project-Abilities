using UnityEngine;
using Zeke.Abilities;
using Zeke.Abilities.Localization;
using Zeke.Stats;

namespace Zeke.Items
{
    [CreateAssetMenu(fileName = "Coffee", menuName = "ScriptableObjects/Items/Items/Coffee", order = 1)]
    public class CoffeeItemData : ItemData
    {
        [field: Space]

        [field: SerializeField] public AbilityType AbilityType { get; private set; }
        [field: SerializeReferenceDropdown, SerializeReference] public IStackStat ExtraChargeSpeed { get; private set; }
        [field: SerializeReferenceDropdown, SerializeReference] public IStackStat ExtraMoveSpeed { get; private set; }

        public override string GetLocalizedDescription
        {
            get
            {
                return LocalizedDescription.GetLocalizedString(new
                {
                    abilityType = AbilityType.GetLocalizedName(),
                    extraChargeSpeed = ExtraChargeSpeed.GetValue(1),
                    extraMoveSpeed = ExtraMoveSpeed.GetValue(1),
                    extraChargeSpeedPerStack = ExtraChargeSpeed.Increase,
                    extraMoveSpeedPerStack = ExtraMoveSpeed.Increase
                });
            }
        }

        public override Item CreateItem(ItemHandler itemHandler, GameObject source)
        {
            return new CoffeeItem(this, itemHandler, source);
        }

        protected override string GenerateDetailedStatDescription(int stacks)
        {
            return $"<style=\"Scaled Stat\">+{ExtraChargeSpeed.GetValue(stacks) * 100f:0.##}%</style> charge speed | " +
                $"<style=\"Scaled Stat\">+{ExtraMoveSpeed.GetValue(stacks):0.##}</style> move speed.";
        }
    }
}