using UnityEngine;
using Zeke.Stats;

namespace Zeke.Items
{
    [CreateAssetMenu(fileName = "Book of Knowledge", menuName = "Item/Items/KnowledgeBook", order = 1)]
    public class KnowledgeBookItemData : ItemData
    {
        [field: SerializeReferenceDropdown, SerializeReference] public IStackStat XPMult { get; private set; }
        [field: SerializeReferenceDropdown, SerializeReference] public IStackStat ExtraMultPerTome { get; private set; }

        [field: Space]

        [field: SerializeField] public ItemData TomeItem { get; private set; }

        public override string Description
        {
            get
            {
                return description.GetLocalizedString(new
                {
                    experienceMultiplier = XPMult,
                    extraMultPerTome = ExtraMultPerTome,
                });
            }
        }

        public override Item CreateItem(GameObject source)
        {
            return new KnowledgeBookItem(this, source);
        }
    }
}