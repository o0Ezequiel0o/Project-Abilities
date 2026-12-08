using UnityEngine;
using Zeke.Stats;

namespace Zeke.Items
{
    [CreateAssetMenu(fileName = "Protein Bar", menuName = "ScriptableObjects/Items/Items/ProteinBar", order = 1)]
    public class ProteinBarItemData : ItemData
    {
        [field: Space]

        [field: SerializeField] public float DistanceRequired { get; private set; }
        [field: SerializeReferenceDropdown, SerializeReference] public IStackStat Healing { get; private set; }
        [field: SerializeField] public float ProcCoefficient { get; private set; } = 1f;

        public override string GetLocalizedDescription
        {
            get
            {
                return LocalizedDescription.GetLocalizedString(new
                {
                    distanceRequired = DistanceRequired,
                    healing = Healing.GetValue(1),
                    healingPerStack = Healing.Increase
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