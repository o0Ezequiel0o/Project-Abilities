using UnityEngine;
using Zeke.Stats;

namespace Zeke.Items
{
    [CreateAssetMenu(fileName = "Heartbeat Scanner", menuName = "ScriptableObjects/Items/Items/HeartbeatScanner", order = 1)]
    public class HeartbeatScannerItemData : ItemData
    {
        [field: SerializeField] public float MissingHealthRatioForStack { get; private set; }
        [field: SerializeReferenceDropdown, SerializeReference] public IStackStat DamageMultPerStack { get; private set; }

        public override string GetLocalizedDescription
        {
            get
            {
                return LocalizedDescription.GetLocalizedString(new
                {
                    missingHealthRatioForStack = MissingHealthRatioForStack,
                    damageMultPerStack = DamageMultPerStack.GetValue(1),
                    damageMultPerStackPerStack = DamageMultPerStack.Increase
                });
            }
        }

        public override Item CreateItem(ItemHandler itemHandler, GameObject source)
        {
            return new HeartbeatScannerItem(this, itemHandler, source);
        }

        protected override string GenerateDetailedStatDescription(int stacks)
        {
            return $"<style=\"Scaled Stat\">{DamageMultPerStack.GetValue(stacks) * 100f:0.##}%</style> damage multiplier per stack.";
        }
    }
}