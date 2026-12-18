using UnityEngine;
using Zeke.DamageSystem;
using Zeke.Stats;

namespace Zeke.Items
{
    [CreateAssetMenu(fileName = "Protein Bar", menuName = "Item/Items/ProteinBar", order = 1)]
    public class ProteinBarItemData : ItemData
    {
        [field: Space]

        [field: SerializeField] public float DistanceRequired { get; private set; }
        [field: SerializeField] public HealthType HealthType { get; private set; }
        [field: SerializeReferenceDropdown, SerializeReference] public IStackStat Healing { get; private set; }
        [field: SerializeField] public float ProcCoefficient { get; private set; } = 1f;

        public override string Description
        {
            get
            {
                return description.GetLocalizedString(new
                {
                    distanceRequired = DistanceRequired,
                    healing = Healing,
                });
            }
        }

        public override Item CreateItem(ItemHandler itemHandler, GameObject source)
        {
            return new ProteinBarItem(this, itemHandler, source);
        }

        protected override string GenerateDetailedStatDescription(int stacks)
        {
            return $"<style=\"Scaled Stat\">{Healing.GetValue(stacks):0.##}</style> healing.";
        }
    }
}