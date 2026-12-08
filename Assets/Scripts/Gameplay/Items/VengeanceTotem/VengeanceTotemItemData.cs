using UnityEngine;
using Zeke.Stats;

namespace Zeke.Items
{
    [CreateAssetMenu(fileName = "Vengeance Totem", menuName = "ScriptableObjects/Items/Items/VengeanceTotem", order = 1)]
    public class VengeanceTotemItemData : ItemData
    {
        [field: SerializeReferenceDropdown, SerializeReference] public IStackStat Damage { get; private set; }
        [field: SerializeField] public float ProcCoefficient { get; private set; }
        [field: SerializeField] public float ArmorPenetration { get; private set; }

        public override string GetLocalizedDescription
        {
            get
            {
                return LocalizedDescription.GetLocalizedString(new
                {
                    damage = Damage.GetValue(1),
                    damagePerStack = Damage.Increase
                });
            }
        }

        public override Item CreateItem(ItemHandler itemHandler, GameObject source)
        {
            return new VengeanceTotemItem(this, itemHandler, source);
        }

        protected override string GenerateDetailedStatDescription(int stacks)
        {
            return $"<style=\"Scaled Stat\">{Damage.GetValue(stacks):0.##}</style> damage.";
        }
    }
}