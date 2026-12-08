using UnityEngine;
using Zeke.Abilities;
using Zeke.Abilities.Localization;
using Zeke.Stats;

namespace Zeke.Items
{
    [CreateAssetMenu(fileName = "Injector", menuName = "ScriptableObjects/Items/Items/Injector", order = 1)]
    public class InjectorItemData : ItemData
    {
        [field: Space]

        [field: SerializeField] public AbilityType AbilityType { get; private set; }
        [field: SerializeReferenceDropdown, SerializeReference] public IStackStat ExtraChargeSpeed { get; private set; }

        public override string GetLocalizedDescription
        {
            get
            {
                return LocalizedDescription.GetLocalizedString(new
                {
                    abilityType = AbilityType.GetLocalizedName(),
                    extraChargeSpeed = ExtraChargeSpeed.GetValue(1),
                    extraChargeSpeedPerStack = ExtraChargeSpeed.Increase
                });
            }
        }

        public override Item CreateItem(ItemHandler itemHandler, GameObject source)
        {
            return new InjectorItem(this, itemHandler, source);
        }

        protected override string GenerateDetailedStatDescription(int stacks)
        {
            return $"<style=\"Scaled Stat\">+{ExtraChargeSpeed.GetValue(stacks) * 100f:0.##}%</style> flat recharge speed.";
        }
    }
}