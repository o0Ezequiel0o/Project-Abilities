using UnityEngine;
using Zeke.Stats;

namespace Zeke.Items
{
    [CreateAssetMenu(fileName = "Halo", menuName = "Item/Items/Halo", order = 1)]
    public class HaloItemData : ItemData
    {
        [field: SerializeReferenceDropdown, SerializeReference] public IStackStat HealthReceivedMult { get; private set; }

        public override string Description
        {
            get
            {
                return description.GetLocalizedString(new
                {
                    healthReceivedMult = HealthReceivedMult,
                });
            }
        }

        public override Item CreateItem(GameObject source)
        {
            return new HaloItem(this, source);
        }
    }
}