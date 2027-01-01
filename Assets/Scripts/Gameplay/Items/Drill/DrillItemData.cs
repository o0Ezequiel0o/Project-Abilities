using UnityEngine;
using Zeke.Stats;

namespace Zeke.Items
{
    [CreateAssetMenu(fileName = "Drill", menuName = "Item/Items/Drill", order = 1)]
    public class DrillItemData : ItemData
    {
        [field: SerializeReferenceDropdown, SerializeReference] public IStackStat FlatMultDamage { get; private set; }
        [field: SerializeReferenceDropdown, SerializeReference] public IStackStat MaxStacks { get; private set; }

        public override string Description
        {
            get
            {
                return description.GetLocalizedString(new
                {
                    flatMultDamage = FlatMultDamage,
                    maxStacks = MaxStacks,
                });
            }
        }

        public override Item CreateItem(GameObject source)
        {
            return new DrillItem(this, source);
        }        
    }
}