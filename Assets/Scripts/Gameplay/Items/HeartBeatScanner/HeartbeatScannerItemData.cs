using UnityEngine;
using Zeke.Stats;

namespace Zeke.Items
{
    [CreateAssetMenu(fileName = "Heartbeat Scanner", menuName = "Item/Items/HeartbeatScanner", order = 1)]
    public class HeartbeatScannerItemData : ItemData
    {
        [field: SerializeField] public float MissingHealthRatioForStack { get; private set; }
        [field: SerializeReferenceDropdown, SerializeReference] public IStackStat DamageMultPerStack { get; private set; }

        public override string Description
        {
            get
            {
                return description.GetLocalizedString(new
                {
                    missingHealthRatioForStack = MissingHealthRatioForStack,
                    damageMultPerStack = DamageMultPerStack,
                });
            }
        }

        public override Item CreateItem(GameObject source)
        {
            return new HeartbeatScannerItem(this, source);
        }
    }
}