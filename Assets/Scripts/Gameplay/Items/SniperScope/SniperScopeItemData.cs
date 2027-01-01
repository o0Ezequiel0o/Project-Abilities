using UnityEngine;
using Zeke.Stats;

namespace Zeke.Items
{
    [CreateAssetMenu(fileName = "Sniper Scope", menuName = "Item/Items/SniperScope", order = 1)]
    public class SniperScopeItemData : ItemData
    {
        [field: SerializeField] public float BaseDamageMultValue { get; private set; } = 1f;
        [field: SerializeReferenceDropdown, SerializeReference] public IStackStat DamageMultIncreasePerMeter { get; private set; }

        public override string Description
        {
            get
            {
                return description.GetLocalizedString(new
                {
                    damageMultiplierIncreasePerMeter = DamageMultIncreasePerMeter,
                });
            }
        }

        public override Item CreateItem(GameObject source)
        {
            return new SniperScopeItem(this, source);
        }
    }
}