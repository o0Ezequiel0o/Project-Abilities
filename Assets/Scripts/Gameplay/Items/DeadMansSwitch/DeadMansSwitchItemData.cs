using UnityEngine;
using Zeke.Stats;

namespace Zeke.Items
{
    [CreateAssetMenu(fileName = "Dead Man's Switch", menuName = "ScriptableObjects/Items/Items/DeadMansSwitch", order = 1)]
    public class DeadMansSwitchItemData : ItemData
    {
        [field: Space]

        [field: SerializeField] public float ArmorPenetration { get; private set; } = 0f;
        [field: SerializeField] public float ProcCoefficient { get; private set; } = 1f;
        [field: SerializeReferenceDropdown, SerializeReference] public IStackStat MinDamage { get; private set; }

        [field: Space]

        [field: SerializeField] public LayerMask HitLayers { get; private set; }
        [field: SerializeField] public LayerMask BlockLayers { get; private set; }
        [field: SerializeReferenceDropdown, SerializeReference] public IStackStat Radius { get; private set; }

        public override string GetLocalizedDescription
        {
            get
            {
                return LocalizedDescription.GetLocalizedString(new
                {
                    minDamage = MinDamage.GetValue(1),
                    radius = Radius.GetValue(1),
                    minDamagePerStack = MinDamage.Increase,
                    radiusPerStack = Radius.Increase
                });
            }
        }

        public override Item CreateItem(ItemHandler itemHandler, GameObject source)
        {
            return new DeadMansSwitchItem(this, itemHandler, source);
        }

        protected override string GenerateDetailedStatDescription(int stacks)
        {
            return $"<style=\"Scaled Stat\">{MinDamage.GetValue(stacks):0.##}</style> min damage | " +
                $"<style=\"Scaled Stat\">{Radius.GetValue(stacks):0.##}</style> radius.";
        }
    }
}