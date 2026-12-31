using UnityEngine;
using Zeke.Stats;

namespace Zeke.Items
{
    [CreateAssetMenu(fileName = "Breaching Charge", menuName = "Item/Items/BreachingCharge", order = 1)]
    public class BreachingChargeItemData : ItemData
    {
        [field: SerializeField] public float RatioRequired { get; private set; }
        [field: SerializeReferenceDropdown, SerializeReference] public IStackStat DamageMultiplier { get; private set; }

        public override string Description
        {
            get
            {
                return description.GetLocalizedString(new
                {
                    ratioRequired = RatioRequired,
                    damageMultiplier = DamageMultiplier
                });
            }
        }

        public override Item CreateItem(GameObject source)
        {
            return new BreachingChargeItem(source, this);
        }

        protected override string GenerateDetailedStatDescription(int stacks)
        {
            return string.Empty;
        }
    }
}