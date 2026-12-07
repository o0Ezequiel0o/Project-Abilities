using UnityEngine;
using Zeke.Stats;

namespace Zeke.Items
{
    [CreateAssetMenu(fileName = "Bloodthirsty Dagger", menuName = "ScriptableObjects/Items/Items/BloodthirstyDagger", order = 1)]
    public class BloodthirstyDaggerItemData : ItemData
    {
        [field: Space]

        [field: SerializeField] public float HealthRatioRequired { get; private set; }
        [field: SerializeReferenceDropdown, SerializeReference] public IStackStat DamageMultiplier { get; private set; }

        public override string GetLocalizedDescription()
        {
            return LocalizedDescription.GetLocalizedString(new
            {
                healthRatioRequired = $"{HealthRatioRequired * 100f:0.##}%",
                damageMultiplier = $"{DamageMultiplier.GetValue(1) * 100f:0.##}%",
                damageMultiplierPerStack = $"+{DamageMultiplier.Increase * 100f:0.##}%",
            });
        }

        public override Item CreateItem(ItemHandler itemHandler, GameObject source)
        {
            return new BloodthirstyDaggerItem(this, itemHandler, source);
        }

        protected override string GenerateDetailedStatDescription(int stacks)
        {
            return $"<style=\"Scaled Stat\">{DamageMultiplier.GetValue(stacks) * 100f:0.##}%</style> damage multiplier.";
        }
    }
}