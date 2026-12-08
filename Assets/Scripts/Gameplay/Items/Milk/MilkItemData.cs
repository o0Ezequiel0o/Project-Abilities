using UnityEngine;
using Zeke.Stats;

namespace Zeke.Items
{
    [CreateAssetMenu(fileName = "Milk", menuName = "ScriptableObjects/Items/Items/Milk", order = 1)]
    public class MilkItemData : ItemData
    {
        [field: SerializeReferenceDropdown, SerializeReference] public IStackStat DamageFlatMult;

        public override string GetLocalizedDescription
        {
            get
            {
                return LocalizedDescription.GetLocalizedString(new
                {
                    damageFlatMultiplier = DamageFlatMult.GetValue(1),
                    damageFlatMultiplierPerStack = DamageFlatMult.Increase
                });
            }
        }

        public override Item CreateItem(ItemHandler itemHandler, GameObject source)
        {
            return new MilkItem(this, itemHandler, source);
        }

        protected override string GenerateDetailedStatDescription(int stacks)
        {
            return $"<style=\"Scaled Stat\">{DamageFlatMult.GetValue(stacks) * 100f:0.##}%</style> flat damage multiplier.";
        }
    }
}