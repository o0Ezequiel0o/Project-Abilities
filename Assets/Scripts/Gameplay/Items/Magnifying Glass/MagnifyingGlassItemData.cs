using UnityEngine;
using Zeke.Stats;

namespace Zeke.Items
{
    [CreateAssetMenu(fileName = "Magnifying Glass", menuName = "Item/Items/MagnifyingGlass", order = 1)]
    public class MagnifyingGlassItemData : ItemData
    {
        [field: Space]
        [field: SerializeField] public float MinDistance { get; private set; }
        [field: SerializeReferenceDropdown, SerializeReference] public IStackStat DamageMult { get; private set; }

        public override string Description
        {
            get
            {
                return description.GetLocalizedString(new
                {
                    minDistance = MinDistance,
                    damageMultiplier = DamageMult,
                });
            }
        }

        public override Item CreateItem(GameObject source)
        {
            return new MagnifyingGlassItem(this, source);
        }
    }
}