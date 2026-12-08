using UnityEngine;

namespace Zeke.Items
{
    [CreateAssetMenu(fileName = "Essence", menuName = "ScriptableObjects/Items/Items/Essence", order = 1)]
    public class EssenceItemData : ItemData
    {
        public override string Description => description.GetLocalizedString();

        public override Item CreateItem(ItemHandler itemHandler, GameObject source)
        {
            return new EssenceItem(this, itemHandler, source);
        }

        protected override string GenerateDetailedStatDescription(int stacks)
        {
            return string.Empty;
        }
    }
}