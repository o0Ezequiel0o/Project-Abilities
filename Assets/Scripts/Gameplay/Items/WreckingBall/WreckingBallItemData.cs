using UnityEngine;
using Zeke.Stats;

namespace Zeke.Items
{
    [CreateAssetMenu(fileName = "Wrecking Ball", menuName = "Item/Items/WreckingBall", order = 1)]
    public class WreckingBallItemData : ItemData
    {
        [field: SerializeReferenceDropdown, SerializeReference] public IStackStat ArmorPerMeter { get; private set; }

        public override string Description
        {
            get
            {
                return description.GetLocalizedString(new
                {
                    armorPerMeter = ArmorPerMeter,
                });
            }
        }

        public override Item CreateItem(GameObject source)
        {
            return new WreckingBallItem(this, source);
        }
    }
}