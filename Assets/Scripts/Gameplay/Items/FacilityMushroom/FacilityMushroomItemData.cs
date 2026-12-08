using UnityEngine;
using Zeke.Stats;

namespace Zeke.Items
{
    [CreateAssetMenu(fileName = "Facility Mushroom", menuName = "ScriptableObjects/Items/Items/FacilityMushroom", order = 1)]
    public class FacilityMushroomItemData : ItemData
    {
        [field: Space]

        [field: SerializeField] public DamageAreaEffect Prefab { get; private set; }

        [field: Space]

        [field: SerializeField] public float MinCooldownRequired { get; private set; } = 1f;
        [field: SerializeReferenceDropdown, SerializeReference] public IStackStat ProcChance { get; private set; }

        [field: Space]

        [field: SerializeReferenceDropdown, SerializeReference] public IStackStat DamageMultiplier { get; private set; }
        [field: SerializeField] public float ArmorPenetration { get; private set; } = 0f;
        [field: SerializeField] public float ProcCoefficient { get; private set; } = 0f;

        [field: Space]

        [field: SerializeField] public float TickInterval { get; private set; } = 1f;

        public override string GetLocalizedDescription
        {
            get
            {
                return LocalizedDescription.GetLocalizedString(new
                {
                    minCooldownRequired = MinCooldownRequired,
                    procChance = ProcChance.GetValue(1),
                });
            }
        }

        public override Item CreateItem(ItemHandler itemHandler, GameObject source)
        {
            return new FacilityMushroomItem(this, itemHandler, source);
        }

        protected override string GenerateDetailedStatDescription(int stacks)
        {
            return $"<style=\"Scaled Stat\">{ProcChance.GetValue(stacks) * 100f:0.##}%</style> proc chance | " +
                $"<style=\"Scaled Stat\">{DamageMultiplier.GetValue(stacks) * 100f:0.##}%</style> damage multiplier.";
        }
    }
}