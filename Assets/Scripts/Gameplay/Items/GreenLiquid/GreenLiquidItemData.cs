using UnityEngine;
using Zeke.Stats;

namespace Zeke.Items
{
    [CreateAssetMenu(fileName = "Green Liquid", menuName = "Item/Items/GreenLiquid", order = 1)]
    public class GreenLiquidItemData : ItemData
    {
        [field: SerializeReferenceDropdown, SerializeReference] public IStackStat ExtraHealthRegen { get; private set; }

        public override string Description
        {
            get
            {
                return description.GetLocalizedString(new
                {
                    extraHealthRegen = ExtraHealthRegen,
                });
            }
        }

        public override Item CreateItem(GameObject source)
        {
            return new GreenLiquidItem(this, source);
        }
    }
}