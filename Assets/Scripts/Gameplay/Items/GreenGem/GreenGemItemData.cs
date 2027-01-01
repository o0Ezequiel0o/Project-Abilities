using UnityEngine;
using Zeke.Stats;

namespace Zeke.Items
{
    [CreateAssetMenu(fileName = "Green Gem", menuName = "Item/Items/GreenGem", order = 1)]
    public class GreenGemItemData : ItemData
    {
        [field: Space]

        [field: SerializeReferenceDropdown, SerializeReference] public IStackStat ExtraHealth { get; private set; }
        [field: SerializeReferenceDropdown, SerializeReference] public IStackStat ExtraHealthRegen { get; private set; }

        public override string Description
        {
            get
            {
                return description.GetLocalizedString(new
                {
                    extraHealth = ExtraHealth,
                    extraHealthRegen = ExtraHealthRegen,
                });
            }
        }

        public override Item CreateItem(GameObject source)
        {
            return new GreenGemItem(this, source);
        }
    }
}