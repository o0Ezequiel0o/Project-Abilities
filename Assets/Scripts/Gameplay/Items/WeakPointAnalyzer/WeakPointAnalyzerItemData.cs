using UnityEngine;
using Zeke.Stats;

namespace Zeke.Items
{
    [CreateAssetMenu(fileName = "Weak-Point Analyzer", menuName = "ScriptableObjects/Items/Items/WeakPointAnalyzer", order = 1)]
    public class WeakPointAnalyzerItemData : ItemData
    {
        [field: SerializeReferenceDropdown, SerializeReference] public IStackStat Chance { get; private set; }
        [field: SerializeField] public float DamageMultiplier { get; private set; }

        public override string GetLocalizedDescription
        {
            get
            {
                return LocalizedDescription.GetLocalizedString(new
                {
                    chance = Chance.GetValue(1),
                    damageMultiplier = DamageMultiplier,
                    chancePerStack = Chance.Increase
                });
            }
        }

        public override Item CreateItem(ItemHandler itemHandler, GameObject source)
        {
            return new WeakPointAnalyzerItem(this, itemHandler, source);
        }

        protected override string GenerateDetailedStatDescription(int stacks)
        {
            return $"<style=\"Scaled Stat\">{Chance.GetValue(stacks):0.##}%</style> chance.";
        }
    }
}