using UnityEngine;
using Zeke.Abilities;
using Zeke.Abilities.Localization;
using Zeke.Stats;

namespace Zeke.Items
{
    [CreateAssetMenu(fileName = "Injector", menuName = "Item/Items/Injector", order = 1)]
    public class InjectorItemData : ItemData
    {
        [field: Space]

        [field: SerializeField] public AbilityType AbilityType { get; private set; }
        [field: SerializeReferenceDropdown, SerializeReference] public IStackStat ExtraChargeSpeed { get; private set; }

        public override string Description
        {
            get
            {
                return description.GetLocalizedString(new
                {
                    abilityType = AbilityType.GetLocalizedName(),
                    extraChargeSpeed = ExtraChargeSpeed,
                });
            }
        }

        public override Item CreateItem(GameObject source)
        {
            return new InjectorItem(this, source);
        }
    }
}