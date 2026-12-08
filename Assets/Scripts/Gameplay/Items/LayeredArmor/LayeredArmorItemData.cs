using UnityEngine;
using Zeke.Stats;

namespace Zeke.Items
{
    [CreateAssetMenu(fileName = "Layered Armor", menuName = "ScriptableObjects/Items/Items/LayeredArmor", order = 1)]
    public class LayeredArmorItemData : ItemData
    {
        [field: SerializeReferenceDropdown, SerializeReference] public IStackStat FlatDamageReduction { get; private set; }

        public override string GetLocalizedDescription
        {
            get
            {
                return LocalizedDescription.GetLocalizedString(new
                {
                    flatDamageReduction = FlatDamageReduction.GetValue(1),
                    flatDamageReductionPerStack = FlatDamageReduction.Increase
                });
            }
        }

        public override Item CreateItem(ItemHandler itemHandler, GameObject source)
        {
            return new LayeredArmorItem(this, itemHandler, source);
        }

        protected override string GenerateDetailedStatDescription(int stacks)
        {
            return $"<style=\"Scaled Stat\">{FlatDamageReduction.GetValue(stacks):0.##}</style> flat damage reduction.";
        }
    }
}