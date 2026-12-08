using UnityEngine;
using Zeke.Stats;
using Zeke.StatusEffects;

namespace Zeke.Items
{
    [CreateAssetMenu(fileName = "Jazz Vinyl", menuName = "ScriptableObjects/Items/Items/JazzVinyl", order = 1)]
    public class JazzVinylItemData : ItemData
    {
        [field: Space]

        [field: SerializeField] public StatusEffectData StatusEffect { get; private set; }
        [field: SerializeReferenceDropdown, SerializeReference] public IStackStat ProcChance { get; private set; }

        public override string GetLocalizedDescription
        {
            get
            {
                return LocalizedDescription.GetLocalizedString(new
                {
                    procChance = ProcChance.GetValue(1),
                    procChancePerStack = ProcChance.Increase
                });
            }
        }

        public override Item CreateItem(ItemHandler itemHandler, GameObject source)
        {
            return new JazzVinylItem(this, itemHandler, source);
        }

        protected override string GenerateDetailedStatDescription(int stacks)
        {
            return $"<style=\"Scaled Stat\">{ProcChance.GetValue(stacks) * 100f:0.##}%</style> proc chance.";
        }
    }
}