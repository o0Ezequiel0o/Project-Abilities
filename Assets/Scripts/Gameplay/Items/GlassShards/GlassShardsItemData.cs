using UnityEngine;
using Zeke.Stats;
using Zeke.StatusEffects;

namespace Zeke.Items
{
    [CreateAssetMenu(fileName = "Glass Shards", menuName = "ScriptableObjects/Items/Items/GlassShards", order = 1)]
    public class GlassShardsItemData : ItemData
    {
        [field: Space]

        [field: SerializeField] public StatusEffectData StatusEffect { get; private set; }
        [field: SerializeReferenceDropdown, SerializeReference] public IStackStat ProcChance { get; private set; }

        public override string GetLocalizedDescription
        {
            get
            {
                return LocalizedDescription.GetLocalizedString(new
                {
                    statusEffect = StatusEffect.name, //TODO: get localized string
                    procChance = ProcChance.GetValue(1),
                    procChancePerStack = ProcChance.Increase
                });
            }
        }

        public override Item CreateItem(ItemHandler itemHandler, GameObject source)
        {
            return new GlassShardsItem(this, itemHandler, source);
        }

        protected override string GenerateDetailedStatDescription(int stacks)
        {
            return $"<style=\"Scaled Stat\">{ProcChance.GetValue(stacks) * 100f:0.##}%</style> proc chance.";
        }
    }
}