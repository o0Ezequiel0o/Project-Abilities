using UnityEngine;
using Zeke.Stats;

namespace Zeke.Items
{
    [CreateAssetMenu(fileName = "Paycheck", menuName = "ScriptableObjects/Items/Items/Paycheck", order = 1)]
    public class PaycheckItemData : ItemData
    {
        [field: Space]

        [field: SerializeField] public float GoldRequiredForStack { get; private set; }
        [field: SerializeReferenceDropdown, SerializeReference] public IStackStat DamageMultPerStack { get; private set; }
        [field: SerializeReferenceDropdown, SerializeReference] public IStackStat DamageMultCap { get; private set; }

        public override string GetLocalizedDescription
        {
            get
            {
                return LocalizedDescription.GetLocalizedString(new
                {
                    goldRequiredForStack = GoldRequiredForStack,
                    damageMultiplierPerStack = DamageMultPerStack.GetValue(1),
                    damageMultiplierCap = DamageMultCap.GetValue(1),
                    damageMultiplierPerStackPerStack = DamageMultPerStack.Increase,
                    damageMultiplierCapPerStack = DamageMultCap.Increase,
                });
            }
        }

        public override Item CreateItem(ItemHandler itemHandler, GameObject source)
        {
            return new PaycheckItem(this, itemHandler, source);
        }

        protected override string GenerateDetailedStatDescription(int stacks)
        {
            return $"<style=\"Scaled Stat\">{DamageMultPerStack.GetValue(stacks) * 100f:0.##}%</style> damage multiplier per stack / " +
                $"<style=\"Scaled Stat\">{DamageMultCap.GetValue(stacks) * 100f:0.##}%</style> cap.";
        }
    }
}