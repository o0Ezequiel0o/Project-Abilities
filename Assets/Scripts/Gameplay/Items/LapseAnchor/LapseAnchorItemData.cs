using UnityEngine;
using Zeke.Stats;

namespace Zeke.Items
{
    [CreateAssetMenu(fileName = "Lapse Anchor", menuName = "Item/Items/LapseAnchor", order = 1)]
    public class LapseAnchorItemData : ItemData
    {
        [field: SerializeField] public LayerMask LayerMask { get; private set; }

        [field: Space]

        [field: SerializeReferenceDropdown, SerializeReference] public IStackStat Radius { get; private set; }
        [field: SerializeReferenceDropdown, SerializeReference] public IStackStat PullForce { get; private set; }

        public override string Description
        {
            get
            {
                return description.GetLocalizedString(new
                {
                    radius = Radius,
                    pullForce = PullForce,
                });
            }
        }

        public override Item CreateItem(GameObject source)
        {
            return new LapseAnchorItem(source, this);
        }

        protected override string GenerateDetailedStatDescription(int stacks)
        {
            return string.Empty;
        }
    }
}