using UnityEngine;
using Zeke.Stats;

namespace Zeke.Items
{
    [CreateAssetMenu(fileName = "Sneakers", menuName = "Item/Items/Sneakers", order = 1)]
    public class SneakersItemData : ItemData
    {
        [field: SerializeReferenceDropdown, SerializeReference] public IStackStat ExtraMoveSpeed { get; private set; }

        public override string Description
        {
            get
            {
                return description.GetLocalizedString(new
                {
                    extraMoveSpeed = ExtraMoveSpeed,
                });
            }
        }

        public override Item CreateItem(GameObject source)
        {
            return new SneakersItem(this, source);
        }
    }
}