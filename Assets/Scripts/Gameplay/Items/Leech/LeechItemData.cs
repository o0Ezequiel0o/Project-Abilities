using UnityEngine;
using Zeke.DamageSystem;
using Zeke.Stats;

namespace Zeke.Items
{
    [CreateAssetMenu(fileName = "Leech", menuName = "Item/Items/Leech", order = 1)]
    public class LeechItemData : ItemData
    {
        [field: SerializeField] public HealthType HealthType { get; private set; }
        [field: SerializeReferenceDropdown, SerializeReference] public IStackStat DamageHealRatio { get; private set; }
        [field: SerializeField] public float ProcCoefficient { get; private set; } = 1f;

        public override string Description
        {
            get
            {
                return description.GetLocalizedString(new
                {
                    damageHealRatio = DamageHealRatio,
                });
            }
        }

        public override Item CreateItem(ItemHandler itemHandler, GameObject source)
        {
            return new LeechItem(this, itemHandler, source);
        }

        protected override string GenerateDetailedStatDescription(int stacks)
        {
            return $"<style=\"Scaled Stat\">{DamageHealRatio.GetValue(stacks) * 100:0.##}%</style> healing.";
        }
    }
}