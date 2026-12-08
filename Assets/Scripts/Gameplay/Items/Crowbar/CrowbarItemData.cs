using UnityEngine;
using Zeke.Stats;

namespace Zeke.Items
{
    [CreateAssetMenu(fileName = "Crowbar", menuName = "ScriptableObjects/Items/Items/Crowbar", order = 1)]
    public class CrowbarItemData : ItemData
    {
        [field: Space]
        [field: SerializeField] public float HealthThreshold { get; private set; }
        [field: SerializeReferenceDropdown, SerializeReference] public IStackStat DamageMult { get; private set; }

        public override string GetLocalizedDescription
        {
            get
            {
                return LocalizedDescription.GetLocalizedString(new
                {
                    healthThreshold = HealthThreshold,
                    damageMultiplier = DamageMult.GetValue(1),
                    damageMultiplierPerStack = DamageMult.Increase
                });
            }
        }

        public override Item CreateItem(ItemHandler itemHandler, GameObject source)
        {
            return new CrowbarItem(this, itemHandler, source);
        }

        protected override string GenerateDetailedStatDescription(int stacks)
        {
            return $"<style=\"Scaled Stat\">{DamageMult.GetValue(stacks) * 100f:0.##}%</style> damage multiplier.";
        }
    }
}