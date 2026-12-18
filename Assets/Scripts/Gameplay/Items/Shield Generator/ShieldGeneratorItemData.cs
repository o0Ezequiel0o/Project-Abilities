using UnityEngine;
using Zeke.DamageSystem;
using Zeke.Stats;

namespace Zeke.Items
{
    [CreateAssetMenu(fileName = "Shield Generator", menuName = "Item/Items/ShieldGenerator", order = 1)]
    public class ShieldGeneratorItemData : ItemData
    {
        [field: SerializeField] public HealthType ShieldType { get; private set; }
        [field: SerializeReferenceDropdown, SerializeReference] public IStackStat ExtraShieldRegen { get; private set; }

        public override string Description
        {
            get
            {
                return description.GetLocalizedString(new
                {
                    extraShieldRegen = ExtraShieldRegen,
                });
            }
        }

        public override Item CreateItem(ItemHandler itemHandler, GameObject source)
        {
            return new ShieldGeneratorItem(this, itemHandler, source);
        }

        protected override string GenerateDetailedStatDescription(int stacks)
        {
            return $"<style=\"Scaled Stat\">+{ExtraShieldRegen.GetValue(stacks):0.##}</style> shield regen.";
        }
    }
}