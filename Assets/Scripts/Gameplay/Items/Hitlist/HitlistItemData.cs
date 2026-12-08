using System.Collections.Generic;
using UnityEngine;
using Zeke.Entities;
using Zeke.Stats;

namespace Zeke.Items
{
    [CreateAssetMenu(fileName = "Hitlist", menuName = "ScriptableObjects/Items/Items/Hitlist", order = 1)]
    public class HitlistItemData : ItemData
    {
        [field: Space]

        [field: SerializeField] public GameObject TargetVisual { get; private set; }

        [field: Space]

        [field: SerializeField] public float SearchRadius { get; private set; }
        [field: SerializeField] public LayerMask TargetLayers { get; private set; }
        [field: SerializeField] public List<EntityType> ValidTypes { get; private set; }

        [field: Space]

        [field: SerializeField] public float Duration { get; private set; }
        [field: SerializeReferenceDropdown, SerializeReference] public IStackStat DamageMultiplier { get; private set; }

        public override string GetLocalizedDescription
        {
            get
            {
                return LocalizedDescription.GetLocalizedString(new
                {
                    duration = Duration,
                    damageMultiplier = DamageMultiplier.GetValue(1),
                    damageMultiplierPerStack = DamageMultiplier.Increase
                });
            }
        }

        public override Item CreateItem(ItemHandler itemHandler, GameObject source)
        {
            return new HitlistItem(this, itemHandler, source);
        }

        protected override string GenerateDetailedStatDescription(int stacks)
        {
            return $"<style=\"Scaled Stat\">{DamageMultiplier.GetValue(stacks)*100f:0.##}%</style> damage multiplier.";
        }
    }
}