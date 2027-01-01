using UnityEngine;
using Zeke.Stats;

namespace Zeke.Items
{
    [CreateAssetMenu(fileName = "Weak-Point Analyzer", menuName = "Item/Items/WeakPointAnalyzer", order = 1)]
    public class WeakPointAnalyzerItemData : ItemData
    {
        [field: SerializeReferenceDropdown, SerializeReference] public IStackStat Chance { get; private set; }
        [field: SerializeField] public float DamageMultiplier { get; private set; }

        public override string Description
        {
            get
            {
                return description.GetLocalizedString(new
                {
                    chance = Chance,
                    damageMultiplier = DamageMultiplier,
                });
            }
        }

        public override Item CreateItem(GameObject source)
        {
            return new WeakPointAnalyzerItem(this, source);
        }
    }
}