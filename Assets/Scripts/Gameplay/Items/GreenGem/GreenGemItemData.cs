using UnityEngine;
using Zeke.Stats;

namespace Zeke.Items
{
    [CreateAssetMenu(fileName = "Green Gem", menuName = "ScriptableObjects/Items/Items/GreenGem", order = 1)]
    public class GreenGemItemData : ItemData
    {
        [field: Space]

        [field: SerializeReferenceDropdown, SerializeReference] public IStackStat ExtraHealth { get; private set; }
        [field: SerializeReferenceDropdown, SerializeReference] public IStackStat ExtraHealthRegen { get; private set; }

        public override string GetLocalizedDescription
        {
            get
            {
                return LocalizedDescription.GetLocalizedString(new
                {
                    extraHealth = ExtraHealth.GetValue(1),
                    extraHealthRegen = ExtraHealthRegen.GetValue(1),
                    extraHealthPerStack = ExtraHealth.Increase,
                    extraHealthRegenPerStack = ExtraHealthRegen.Increase,
                });
            }
        }

        public override Item CreateItem(ItemHandler itemHandler, GameObject source)
        {
            return new GreenGemItem(this, itemHandler, source);
        }

        protected override string GenerateDetailedStatDescription(int stacks)
        {
            return $"<style=\"Scaled Stat\">+{ExtraHealth.GetValue(stacks):0.##}</style> max health | " +
                $"<style=\"Scaled Stat\">+{ExtraHealthRegen.GetValue(stacks):0.##}</style> health regen.";
        }
    }
}