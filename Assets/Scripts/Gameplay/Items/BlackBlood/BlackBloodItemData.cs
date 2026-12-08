using UnityEngine;
using Zeke.Stats;
using Zeke.StatusEffects;

namespace Zeke.Items
{
    [CreateAssetMenu(fileName = "Black Blood", menuName = "ScriptableObjects/Items/Items/BlackBlood", order = 1)]
    public class BlackBloodItemData : ItemData
    {
        [field: Space]

        [field: SerializeReferenceDropdown, SerializeReference] public IStackStat Cooldown { get; private set; }
        [field: SerializeField] public float DamageReductionRatio { get; private set; }

        [field: Space] 
        [field: SerializeField] public StatusEffectData DisplayEffect { get; private set; }

        public override string GetLocalizedDescription
        {
            get
            {
                return LocalizedDescription.GetLocalizedString(new
                {
                    cooldown = Cooldown.GetValue(1),
                    damageReductionRatio = DamageReductionRatio,

                    cooldownPerStack = Cooldown.Increase
                });
            }
        }

        public override Item CreateItem(ItemHandler itemHandler, GameObject source)
        {
            return new BlackBloodItem(this, itemHandler, source);
        }

        protected override string GenerateDetailedStatDescription(int stacks)
        {
            return $"<style=\"Scaled Stat\">{DamageReductionRatio * 100f:0.##}%</style> damage reduction | <style=\"Scaled Stat\">{Cooldown.GetValue(stacks):0.##}s</style> cooldown.";
        }
    }
}