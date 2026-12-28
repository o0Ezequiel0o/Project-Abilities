using UnityEngine;
using Zeke.Stats;

namespace Zeke.Items
{
    [CreateAssetMenu(fileName = "Glass Ball", menuName = "Item/Items/GlassBall", order = 1)]
    public class GlassBallItemData : ItemData
    {
        [field: Space]

        [field: SerializeField] public GameObject ActiveVisual { get; private set; }

        [field: Space]

        [field: SerializeField] public float Cooldown { get; private set; }
        [field: SerializeReferenceDropdown, SerializeReference] public IStackStat Armor { get; private set; }
        [field: SerializeReferenceDropdown, SerializeReference] public IStackStat DamageRatioBonus { get; private set; }

        public override string Description
        {
            get
            {
                return description.GetLocalizedString(new
                {
                    cooldown = Cooldown,
                    armor = Armor,
                    damageRatioBonus = DamageRatioBonus
                });
            }
        }

        public override Item CreateItem(GameObject source)
        {
            return new GlassBallItem(this, source);
        }

        protected override string GenerateDetailedStatDescription(int stacks)
        {
            return $"<style=\"Scaled Stat\">{Armor.GetValue(stacks):0.##}</style> armor.";
        }
    }
}