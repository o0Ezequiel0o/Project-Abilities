using UnityEngine;
using Zeke.Stats;
using Zeke.StatusEffects;

namespace Zeke.Items
{
    [CreateAssetMenu(fileName = "Thorns", menuName = "ScriptableObjects/Items/Items/Thorns", order = 1)]
    public class ThornsItemData : ItemData
    {
        [field: Space]

        [field: SerializeField] public StatusEffectData Effect { get; private set; }
        [field: SerializeReferenceDropdown, SerializeReference] public IStackStat Stacks { get; private set; }
        [field: SerializeReferenceDropdown, SerializeReference] public IStackStat ExtraHealthRegen { get; private set; }

        public override string GetLocalizedDescription
        {
            get
            {
                return LocalizedDescription.GetLocalizedString(new
                {
                    stacks = Stacks.GetValue(1),
                    extraHealthRegen = ExtraHealthRegen.GetValue(1),
                    stacksPerStack = Stacks.Increase,
                    extraHealthRegenePerStack = ExtraHealthRegen.Increase
                });
            }
        }

        public override Item CreateItem(ItemHandler itemHandler, GameObject source)
        {
            return new ThornsItem(this, itemHandler, source);
        }

        protected override string GenerateDetailedStatDescription(int stacks)
        {
            return $"<style=\"Scaled Stat\">+{ExtraHealthRegen.GetValue(stacks):0.##}</style> health regen | " +
                $"<style=\"Scaled Stat\">{Stacks.GetValue(stacks):0.##}</style> {Effect.name} stacks.";
        }
    }
}