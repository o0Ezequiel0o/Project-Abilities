using UnityEngine;
using Zeke.Stats;

namespace Zeke.Items
{
    [CreateAssetMenu(fileName = "Copper Wires", menuName = "ScriptableObjects/Items/Items/CopperWires", order = 1)]
    public class CopperWiresItemData : ItemData
    {
        [field: Space]

        [field: SerializeField] public float ProcChance { get; private set; }
        [field: SerializeField] public float ProcCoefficient { get; private set; }
        [field: SerializeField] public float ArmorPenetration { get; private set; }

        [field: Space]

        [field: SerializeField] public LayerMask HitLayers { get; private set; }
        [field: SerializeField] public LayerMask BlockLayers { get; private set; }
        [field: SerializeReferenceDropdown, SerializeReference] public IStackStat MaxTargets { get; private set; }
        [field: SerializeReferenceDropdown, SerializeReference] public IStackStat Radius { get; private set; }

        public override string GetLocalizedDescription
        {
            get
            {
                return LocalizedDescription.GetLocalizedString(new
                {
                    procChance = ProcChance,
                    maxTargets = MaxTargets.GetValue(1),
                    radius = Radius.GetValue(1),
                    maxTargetsPerStack = MaxTargets.Increase,
                    radiusPerStack = Radius.Increase
                });
            }
        }

        public override Item CreateItem(ItemHandler itemHandler, GameObject source)
        {
            return new CopperWiresItem(this, itemHandler, source);
        }

        protected override string GenerateDetailedStatDescription(int stacks)
        {
            return $"<style=\"Scaled Stat\">{MaxTargets.GetValue(stacks):0.##}</style> max targets | " +
                $"<style=\"Scaled Stat\">{Radius.GetValue(stacks):0.##}</style> radius.";
        }
    }
}