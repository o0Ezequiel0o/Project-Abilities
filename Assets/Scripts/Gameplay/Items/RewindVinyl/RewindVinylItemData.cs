using UnityEngine;
using Zeke.Stats;

namespace Zeke.Items
{
    [CreateAssetMenu(fileName = "Rewind Vinyl", menuName = "Item/Items/RewindVinyl", order = 1)]
    public class RewindVinylItemData : ItemData
    {
        [field: Space]
        [field: SerializeReferenceDropdown, SerializeReference] public IStackStat Chance { get; private set; }
        [field: SerializeReferenceDropdown, SerializeReference] public IStackStat Cooldown { get; private set; }
        [field: SerializeField] public float ReduceAmount { get; private set;  }

        public override string Description
        {
            get
            {
                return description.GetLocalizedString(new
                {
                    chance = Chance,
                    cooldown = Cooldown,
                    reduceAmount = ReduceAmount
                });
            }
        }

        public override Item CreateItem(GameObject source)
        {
            return new RewindVinylItem(source, this);
        }

        protected override string GenerateDetailedStatDescription(int stacks)
        {
            return string.Empty;
        }
    }
}