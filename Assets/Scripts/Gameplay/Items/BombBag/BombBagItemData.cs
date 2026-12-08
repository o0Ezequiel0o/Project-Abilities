using UnityEngine;
using Zeke.Abilities;
using Zeke.Stats;
using Zeke.Abilities.Localization;

namespace Zeke.Items
{
    [CreateAssetMenu(fileName = "Bomb Bag", menuName = "ScriptableObjects/Items/Items/BombBag", order = 1)]
    public class BombBagItemData : ItemData
    {
        [field: Space]
        [field: SerializeField] public BombItemBomb BombPrefab { get; private set; }
        [field: SerializeField] public AbilityType AbilityType { get; private set; }

        [field: Space]

        [field: SerializeReferenceDropdown, SerializeReference] public IStackStat Damage { get; private set; }
        [field: SerializeField] public float ArmorPenetration { get; private set; }
        [field: SerializeField] public float ProcCoefficient { get ; private set; }
        [field: SerializeField] public float Knockback { get; private set; }

        [field: Space]

        [field: SerializeField] public float Cooldown { get; private set; }
        [field: SerializeField] public float Radius { get; private set; }
        [field: SerializeField] public float Fuse { get; private set; }

        public override string GetLocalizedDescription
        {
            get
            {
                return LocalizedDescription.GetLocalizedString(new
                {
                    abilityType = AbilityType.GetLocalizedName(),
                    cooldown = Cooldown,
                    damage = Damage.GetValue(1),
                    damagePerStack = Damage.Increase
                });
            }
        }

        public override Item CreateItem(ItemHandler itemHandler, GameObject source)
        {
            return new BombBagItem(this, itemHandler, source);
        }

        protected override string GenerateDetailedStatDescription(int stacks)
        {
            return $"<style=\"Scaled Stat\">{Damage.GetValue(stacks):0.##}</style> damage.";
        }
    }
}