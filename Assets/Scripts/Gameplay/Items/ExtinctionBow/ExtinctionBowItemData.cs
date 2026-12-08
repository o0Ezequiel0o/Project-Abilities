using System.Collections.Generic;
using UnityEngine;
using Zeke.Entities;
using Zeke.Stats;

namespace Zeke.Items
{
    [CreateAssetMenu(fileName = "Extinction Bow", menuName = "ScriptableObjects/Items/Items/ExtinctionBow", order = 1)]
    public class ExtinctionBowItemData : ItemData
    {
        [field: Space]

        [field: SerializeField] public List<EntityType> Types = new List<EntityType>();
        [field: SerializeReferenceDropdown, SerializeReference] public IStackStat DamageMultiplier { get; private set; }

        public override string GetLocalizedDescription
        {
            get
            {
                return LocalizedDescription.GetLocalizedString(new
                {
                    damageMultiplier = DamageMultiplier.GetValue(1),
                    damageMultiplierPerStack = DamageMultiplier.Increase
                });
            }
        }

        public override Item CreateItem(ItemHandler itemHandler, GameObject source)
        {
            return new ExtinctionBowItem(this, itemHandler, source);
        }

        protected override string GenerateDetailedStatDescription(int stacks)
        {
            return $"<style=\"Scaled Stat\">{DamageMultiplier.GetValue(stacks) * 100f:0.##}%</style> damage multiplier.";
        }
    }
}