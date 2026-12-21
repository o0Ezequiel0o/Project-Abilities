using UnityEngine;

namespace Zeke.Items
{
    [CreateAssetMenu(fileName = "Essence", menuName = "Item/Items/Essence", order = 1)]
    public class EssenceItemData : ItemData
    {
        public override string Description => description.GetLocalizedString();

        public override Item CreateItem(GameObject source)
        {
            return new EssenceItem(this, source);
        }

        protected override string GenerateDetailedStatDescription(int stacks)
        {
            return string.Empty;
        }
    }
}