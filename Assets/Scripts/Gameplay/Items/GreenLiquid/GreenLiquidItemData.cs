using UnityEngine;
using Zeke.Stats;

namespace Zeke.Items
{
    [CreateAssetMenu(fileName = "Green Liquid", menuName = "ScriptableObjects/Items/Items/GreenLiquid", order = 1)]
    public class GreenLiquidItemData : ItemData
    {
        [field: SerializeReferenceDropdown, SerializeReference] public IStackStat ExtraHealthRegen { get; private set; }

        public override string GetLocalizedDescription
        {
            get
            {
                return LocalizedDescription.GetLocalizedString(new
                {
                    extraHealthRegen = ExtraHealthRegen.GetValue(1),
                    extraHealthRegenPerStack = ExtraHealthRegen.Increase
                });
            }
        }

        public override Item CreateItem(ItemHandler itemHandler, GameObject source)
        {
            return new GreenLiquidItem(this, itemHandler, source);
        }

        protected override string GenerateDetailedStatDescription(int stacks)
        {
            return $"<style=\"Scaled Stat\">+{ExtraHealthRegen.GetValue(stacks):0.##}</style> health regen.";
        }
    }
}