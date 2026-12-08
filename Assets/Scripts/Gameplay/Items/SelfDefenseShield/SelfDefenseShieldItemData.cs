using UnityEngine;
using Zeke.Stats;

namespace Zeke.Items
{
    [CreateAssetMenu(fileName = "Self-Defense Shield", menuName = "ScriptableObjects/Items/Items/SelfDefenseShield", order = 1)]
    public class SelfDefenseShieldItemData : ItemData
    {
        [field: SerializeReferenceDropdown, SerializeReference] public IStackStat ExtraShield { get; private set; }

        public override string GetLocalizedDescription
        {
            get
            {
                return LocalizedDescription.GetLocalizedString(new
                {
                    extraShield = ExtraShield.GetValue(1),
                    extraShieldPerStack = ExtraShield.Increase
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