using UnityEngine;
using Zeke.Stats;
using Zeke.StatusEffects;

namespace Zeke.Items
{
    [CreateAssetMenu(fileName = "Thorns", menuName = "Item/Items/Thorns", order = 1)]
    public class ThornsItemData : ItemData
    {
        [field: Space]

        [field: SerializeField] public StatusEffectData Effect { get; private set; }
        [field: SerializeReferenceDropdown, SerializeReference] public IStackStat Stacks { get; private set; }
        [field: SerializeReferenceDropdown, SerializeReference] public IStackStat ExtraHealthRegen { get; private set; }

        public override string Description
        {
            get
            {
                return description.GetLocalizedString(new
                {
                    stacks = Stacks,
                    extraHealthRegen = ExtraHealthRegen,
                });
            }
        }

        public override Item CreateItem(GameObject source)
        {
            return new ThornsItem(this, source);
        }
    }
}