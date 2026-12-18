using UnityEngine;
using Zeke.DamageSystem;
using Zeke.Stats;

namespace Zeke.Items
{
    [CreateAssetMenu(fileName = "Self-Defense Shield", menuName = "Item/Items/SelfDefenseShield", order = 1)]
    public class SelfDefenseShieldItemData : ItemData
    {
        [field: SerializeField] public HealthType ShieldType { get; private set; }
        [field: SerializeReferenceDropdown, SerializeReference] public IStackStat ExtraShield { get; private set; }

        public override string Description
        {
            get
            {
                return description.GetLocalizedString(new
                {
                    extraShield = ExtraShield,
                });
            }
        }

        public override Item CreateItem(ItemHandler itemHandler, GameObject source)
        {
            return new SelfDefenseShieldItem(this, itemHandler, source);
        }

        protected override string GenerateDetailedStatDescription(int stacks)
        {
            return $"<style=\"Scaled Stat\">+{ExtraShield.GetValue(stacks):0.##}</style> shield.";
        }
    }
}