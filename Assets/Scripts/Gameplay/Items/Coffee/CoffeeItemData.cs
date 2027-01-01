using UnityEngine;
using Zeke.Abilities;
using Zeke.Abilities.Localization;
using Zeke.Stats;

namespace Zeke.Items
{
    [CreateAssetMenu(fileName = "Coffee", menuName = "Item/Items/Coffee", order = 1)]
    public class CoffeeItemData : ItemData
    {
        [field: Space]

        [field: SerializeField] public AbilityType AbilityType { get; private set; }
        [field: SerializeReferenceDropdown, SerializeReference] public IStackStat ExtraChargeSpeed { get; private set; }
        [field: SerializeReferenceDropdown, SerializeReference] public IStackStat ExtraMoveSpeed { get; private set; }

        public override string Description
        {
            get
            {
                return description.GetLocalizedString(new
                {
                    abilityType = AbilityType.GetLocalizedName(),
                    extraChargeSpeed = ExtraChargeSpeed,
                    extraMoveSpeed = ExtraMoveSpeed,
                });
            }
        }

        public override Item CreateItem(GameObject source)
        {
            return new CoffeeItem(this, source);
        }
    }
}