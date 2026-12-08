using UnityEngine;
using Zeke.Stats;

namespace Zeke.Items
{
    [CreateAssetMenu(fileName = "Boxing Glove", menuName = "ScriptableObjects/Items/Items/BoxingGlove", order = 1)]
    public class BoxingGloveItemData : ItemData
    {
        [field: SerializeReferenceDropdown, SerializeReference] public IStackStat Knockback { get; private set; }

        public override string GetLocalizedDescription
        {
            get
            {
                return LocalizedDescription.GetLocalizedString(new
                {
                    knockback = Knockback.GetValue(1),
                    knockbackPerStack = Knockback.Increase
                });
            }
        }

        public override Item CreateItem(ItemHandler itemHandler, GameObject source)
        {
            return new BoxingGloveItem(this, itemHandler, source);
        }

        protected override string GenerateDetailedStatDescription(int stacks)
        {
            return $"+<style=\"Scaled Stat\">{Knockback.GetValue(stacks):0.##}</style> knockback.";
        }
    }
}