using UnityEngine;
using Zeke.Stats;
using Zeke.StatusEffects;

namespace Zeke.Items
{
    [CreateAssetMenu(fileName = "Gasoline", menuName = "ScriptableObjects/Items/Items/Gasoline", order = 1)]
    public class GasolineItemData : ItemData
    {
        [field: Space]
        [field: SerializeReferenceDropdown, SerializeReference] public IStackStat Radius { get; private set; }
        [field: SerializeField] public StatusEffectData StatusEffectToApply { get; private set; }
        [field: SerializeField] public LayerMask HitLayers { get; private set; }

        public override string GetLocalizedDescription
        {
            get
            {
                return LocalizedDescription.GetLocalizedString(new
                {
                    radius = Radius.GetValue(1),
                    radiusPerStack = Radius.Increase
                });
            }
        }

        public override Item CreateItem(ItemHandler itemHandler, GameObject source)
        {
            return new GasolineItem(this, itemHandler, source);
        }

        protected override string GenerateDetailedStatDescription(int stacks)
        {
            return $"<style=\"Scaled Stat\">{Radius.GetValue(stacks):0.##}</style> radius.";
        }
    }
}