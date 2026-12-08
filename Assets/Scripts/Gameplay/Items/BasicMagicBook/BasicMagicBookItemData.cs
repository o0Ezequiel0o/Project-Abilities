using UnityEngine;
using Zeke.Stats;

namespace Zeke.Items
{
    [CreateAssetMenu(fileName = "Basic Magic Book", menuName = "ScriptableObjects/Items/Items/BasicMagicBook", order = 1)]
    public class BasicMagicBookItemData : ItemData
    {
        [field: SerializeReferenceDropdown, SerializeReference] public IStackStat Levels { get; private set; }

        public override string GetLocalizedDescription
        {
            get
            {
                return LocalizedDescription.GetLocalizedString(new
                {
                    levels = Levels.GetValue(1),
                    levelsPerStack = Levels.Increase
                });
            }
        }

        public override Item CreateItem(ItemHandler itemHandler, GameObject source)
        {
            return new BasicMagicBookItem(this, itemHandler, source);
        }

        protected override string GenerateDetailedStatDescription(int stacks)
        {
            return $"<style=\"Scaled Stat\">+{Levels.GetValue(stacks) * 100:0.##}%</style> xp.";
        }
    }
}