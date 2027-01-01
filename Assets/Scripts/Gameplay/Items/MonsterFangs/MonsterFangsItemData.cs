using UnityEngine;
using Zeke.Stats;

namespace Zeke.Items
{
    [CreateAssetMenu(fileName = "Monster Fangs", menuName = "Item/Items/MonsterFangs", order = 1)]
    public class MonsterFangsItemData : ItemData
    {
        [field: Space]

        [field: SerializeReferenceDropdown, SerializeReference] public IStackStat ExtraHealth { get; private set; }
        [field: SerializeReferenceDropdown, SerializeReference] public IStackStat MaxStacks { get; private set; }

        public override string Description
        {
            get
            {
                return description.GetLocalizedString(new
                {
                    extraHealth = ExtraHealth,
                    maxStacks = MaxStacks,
                });
            }
        }

        public override Item CreateItem(GameObject source)
        {
            return new MonsterFangsItem(this, source);
        }
    }
}