using UnityEngine;
using Zeke.Stats;

namespace Zeke.Items
{
    [CreateAssetMenu(fileName = "Dice", menuName = "ScriptableObjects/Items/Items/Dice", order = 1)]
    public class DiceItemData : ItemData
    {
        [field: SerializeReferenceDropdown, SerializeReference] public IStackStat ExtraLuck { get; private set; }

        public override string GetLocalizedDescription
        {
            get
            {
                return LocalizedDescription.GetLocalizedString(new
                {
                    luck = ExtraLuck.GetValue(1),
                    luckPerStack = ExtraLuck.Increase
                });
            }
        }

        public override Item CreateItem(ItemHandler itemHandler, GameObject source)
        {
            return new DiceItem(this, itemHandler, source);
        }

        protected override string GenerateDetailedStatDescription(int stacks)
        {
            return $"<style=\"Scaled Stat\">+{Mathf.FloorToInt(ExtraLuck.GetValue(stacks))}</style> luck.";
        }
    }
}