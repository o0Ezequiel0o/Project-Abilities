using UnityEngine;
using Zeke.DamageSystem;
using Zeke.Stats;

namespace Zeke.Items
{
    [CreateAssetMenu(fileName = "Blood Debt", menuName = "Item/Items/BloodDebt", order = 1)]
    public class BloodDebtItemData : ItemData
    {
        [field: SerializeField] public HealthType HealthType { get; private set; }
        [field: SerializeReferenceDropdown, SerializeReference] public IStackStat Healing { get; private set; }
        [field: SerializeField] public float ProcCoefficient { get; private set; } = 1f;

        public override string Description
        {
            get
            {
                return description.GetLocalizedString(new
                {
                    healing = Healing,
                });
            }
        }

        public override Item CreateItem(ItemHandler itemHandler, GameObject source)
        {
            return new BloodDebtItem(this, itemHandler, source);
        }

        protected override string GenerateDetailedStatDescription(int stacks)
        {
            return $"<style=\"Scaled Stat\">{Healing.GetValue(stacks):0.##}</style> healing.";
        }
    }
}