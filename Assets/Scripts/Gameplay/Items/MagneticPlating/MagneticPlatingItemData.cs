using UnityEngine;
using Zeke.DamageSystem;
using Zeke.Stats;

namespace Zeke.Items
{
    [CreateAssetMenu(fileName = "Magnetic Plating", menuName = "Item/Items/Magnetic Plating", order = 1)]
    public class MagneticPlatingItemData : ItemData
    {
        [field: SerializeReferenceDropdown, SerializeReference] public IStackStat ExtraShield { get; private set; }
        [field: SerializeReferenceDropdown, SerializeReference] public IStackStat ExtraArmor { get; private set; }
        [field: SerializeField] public HealthType ShieldType { get; private set; }

        [field: Space]

        [field: SerializeField] public float ShieldRatioRequired { get; private set; }

        public override string Description
        {
            get
            {
                return description.GetLocalizedString(new
                {
                    extraShield = ExtraShield,
                    extraArmor = ExtraArmor,
                    shieldRatioRequired = ShieldRatioRequired
                });
            }
        }

        public override Item CreateItem(ItemHandler itemHandler, GameObject source)
        {
            return new MagneticPlatingItem(this, itemHandler, source);
        }

        protected override string GenerateDetailedStatDescription(int stacks)
        {
            return $"<style=\"Scaled Stat\">+{ExtraShield.GetValue(stacks):0.##}</style> max shield | " +
                $"<style=\"Scaled Stat\">{ExtraArmor.GetValue(stacks):0.##}</style> armor.";
        }
    }
}