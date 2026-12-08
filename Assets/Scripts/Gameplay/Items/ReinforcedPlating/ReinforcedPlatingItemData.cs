using UnityEngine;
using Zeke.Stats;

namespace Zeke.Items
{
    [CreateAssetMenu(fileName = "Reinforced Plating", menuName = "ScriptableObjects/Items/Items/ReinforcedPlating", order = 1)]
    public class ReinforcedPlatingItemData : ItemData
    {
        [field: SerializeReferenceDropdown, SerializeReference] public IStackStat ExtraArmor { get; private set; }

        public override string GetLocalizedDescription
        {
            get
            {
                return LocalizedDescription.GetLocalizedString(new
                {
                    extraArmor = ExtraArmor.GetValue(1),
                    extraArmorPerStack = ExtraArmor.Increase
                });
            }
        }

        public override Item CreateItem(ItemHandler itemHandler, GameObject source)
        {
            return new ReinforcedPlatingItem(this, itemHandler, source);
        }

        protected override string GenerateDetailedStatDescription(int stacks)
        {
            return $"<style=\"Scaled Stat\">+{ExtraArmor.GetValue(stacks):0.##}</style> armor.";
        }
    }
}