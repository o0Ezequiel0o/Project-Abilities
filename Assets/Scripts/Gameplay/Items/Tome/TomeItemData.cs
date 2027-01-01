using UnityEngine;
using Zeke.Stats;

namespace Zeke.Items
{
    [CreateAssetMenu(fileName = "Tome", menuName = "Item/Items/Tome", order = 1)]
    public class TomeItemData : ItemData
    {
        [field: SerializeReferenceDropdown, SerializeReference] public IStackStat XPFlatMult { get; private set; }

        public override string Description
        {
            get
            {
                return description.GetLocalizedString(new
                {
                    experienceFlatMultiplier = XPFlatMult,
                });
            }
        }

        public override Item CreateItem(GameObject source)
        {
            return new TomeItem(this, source);
        }
    }
}