using UnityEngine;
using Zeke.Stats;

namespace Zeke.Items
{
    [CreateAssetMenu(fileName = "Flungus", menuName = "ScriptableObjects/Items/Items/Flungus", order = 1)]
    public class FlungusItemData : ItemData
    {
        [field: Space]
        [field: SerializeField] public float HealCooldown { get; private set; }
        [field: SerializeField] public float ActivateDelay { get; private set; }
        [field: SerializeField] public GameObject Particles { get; private set; }
        [field: SerializeField] public LayerMask HitLayers { get; private set; }
        [field: SerializeReferenceDropdown, SerializeReference] public IStackStat Healing { get; private set; }
        [field: SerializeReferenceDropdown, SerializeReference] public IStackStat Radius { get; private set; }
        [field: SerializeField] public float ProcCoefficient { get; private set; } = 0.25f;
        [field: SerializeField] public float MoveSensitivity { get; private set; } = 0.001f;

        public override string GetLocalizedDescription
        {
            get
            {
                return LocalizedDescription.GetLocalizedString(new
                {
                    healing = Healing.GetValue(1),
                    radius = Radius.GetValue(1),
                    healingPerStack = Healing.Increase,
                    radiusPerStack = Radius.Increase
                });
            }
        }

        public override Item CreateItem(ItemHandler itemHandler, GameObject source)
        {
            return new FlungusItem(this, itemHandler, source);
        }

        protected override string GenerateDetailedStatDescription(int stacks)
        {
            return $"<style=\"Scaled Stat\">{Healing.GetValue(stacks):0.##}</style> healing | " +
                $"<style=\"Scaled Stat\">{Radius.GetValue(stacks):0.##}</style> radius.";
        }
    }
}