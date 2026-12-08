using UnityEngine;
using Zeke.Stats;

namespace Zeke.Items
{
    [CreateAssetMenu(fileName = "WD-04", menuName = "ScriptableObjects/Items/Items/WD04", order = 1)]
    public class WD04ItemData : ItemData
    {
        [field: Space]

        [field: SerializeReferenceDropdown, SerializeReference] public IStackStat ExtraMoveSpeed { get; private set; }
        [field: SerializeReferenceDropdown, SerializeReference] public IStackStat ExtraRotationSpeed { get; private set; }

        public override string GetLocalizedDescription
        {
            get
            {
                return LocalizedDescription.GetLocalizedString(new
                {
                    extraMoveSpeed = ExtraMoveSpeed.GetValue(1),
                    extraRotationSpeed = ExtraRotationSpeed.GetValue(1),
                    extraMoveSpeedPerStack = ExtraMoveSpeed.Increase,
                    extraRotationSpeedPerStack = ExtraRotationSpeed.Increase,
                });
            }
        }

        public override Item CreateItem(ItemHandler itemHandler, GameObject source)
        {
            return new WD04Item(this, itemHandler, source);
        }

        protected override string GenerateDetailedStatDescription(int stacks)
        {
            return $"<style=\"Scaled Stat\">+{ExtraMoveSpeed.GetValue(stacks):0.##}</style> move speed | " +
                $"<style=\"Scaled Stat\">+{ExtraRotationSpeed.GetValue(stacks):0.##}°</style> rotation speed.";
        }
    }
}