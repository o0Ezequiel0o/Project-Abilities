using UnityEngine;
using Zeke.Stats;

namespace Zeke.Items
{
    [CreateAssetMenu(fileName = "Warp Clock", menuName = "ScriptableObjects/Items/Items/WarpClock", order = 1)]
    public class WarpClockItemData : ItemData
    {
        [field: Space]

        [field: SerializeField, Min(0f)] public float StoreTime { get; private set; }
        [field: SerializeField, Min(0f)] public float TriggerTimeRequired { get; private set; }

        [field: Space]

        [field: SerializeReferenceDropdown, SerializeReference] public IStackStat DamageHealRatio { get; private set; }
        [field: SerializeField] public float ProcCoefficient { get; private set; } = 1f;
        [field: SerializeField] public float HealTickTime { get; private set; }
        [field: SerializeField, Min(1)] public int HealTicks { get; private set; }

        public override string GetLocalizedDescription
        {
            get
            {
                return LocalizedDescription.GetLocalizedString(new
                {
                    storeTime = StoreTime,
                    triggerTimeRequired = TriggerTimeRequired,
                    damageHealRatio = DamageHealRatio.GetValue(1),
                    healTickTime = HealTickTime,
                    healTicks = HealTicks,
                    damageHealRatioPerStack = DamageHealRatio.Increase
                });
            }
        }

        public override Item CreateItem(ItemHandler itemHandler, GameObject source)
        {
            return new WarpClockItem(this, itemHandler, source);
        }

        protected override string GenerateDetailedStatDescription(int stacks)
        {
            return $"<style=\"Scaled Stat\">{DamageHealRatio.GetValue(stacks) * 100f:0.##}%</style> healing from damage.";
        }
    }
}