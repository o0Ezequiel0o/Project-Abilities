using UnityEngine;
using Zeke.Stats;

namespace Zeke.Items
{
    [CreateAssetMenu(fileName = "Layered Armor", menuName = "Item/Items/LayeredArmor", order = 1)]
    public class LayeredArmorItemData : ItemData
    {
        [field: SerializeReferenceDropdown, SerializeReference] public IStackStat FlatDamageReduction { get; private set; }

        public override string Description
        {
            get
            {
                return description.GetLocalizedString(new
                {
                    flatDamageReduction = FlatDamageReduction,
                });
            }
        }

        public override Item CreateItem(GameObject source)
        {
            return new LayeredArmorItem(this, source);
        }
    }
}