using UnityEngine;
using Zeke.DamageSystem;
using Zeke.Stats;

namespace Zeke.Items
{
    [CreateAssetMenu(fileName = "Riot Shield", menuName = "Item/Items/RiotShield", order = 1)]
    public class RiotShieldItemData : ItemData
    {
        [field: Space]

        [field: SerializeField] public HealthType ShieldType { get; private set; }
        [field: SerializeReferenceDropdown, SerializeReference] public IStackStat ExtraShield { get; private set; }
        [field: SerializeReferenceDropdown, SerializeReference] public IStackStat ExtraShieldRegen { get; private set; }

        public override string Description
        {
            get
            {
                return description.GetLocalizedString(new
                {
                    extraShield = ExtraShield,
                    extraShieldRegen = ExtraShieldRegen,
                });
            }
        }

        public override Item CreateItem(ItemHandler itemHandler, GameObject source)
        {
            return new RiotShieldItem(this, itemHandler, source);
        }

        protected override string GenerateDetailedStatDescription(int stacks)
        {
            return $"<style=\"Scaled Stat\">+{ExtraShield.GetValue(stacks):0.##}</style> shield | " +
                $"<style=\"Scaled Stat\">+{ExtraShieldRegen.GetValue(stacks):0.##}</style> shield regen.";
        }
    }
}