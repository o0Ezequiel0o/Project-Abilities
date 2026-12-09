using UnityEngine;
using Zeke.Stats;

namespace Zeke.StatusEffects
{
    [CreateAssetMenu(fileName = "Slow", menuName = "ScriptableObjects/Status Effects/Slow", order = 1)]
    public class SlowStatusData : StatusEffectData<SlowStatusData>
    {
        [field: SerializeField] public float Duration { get; private set; }
        [field: SerializeReferenceDropdown, SerializeReference] public IStackStat MoveSpeedMultiplier { get; private set; }

        public override string Description
        {
            get
            {
                return description.GetLocalizedString(new
                {
                    duration = Duration,
                    moveSpeedMultiplier = MoveSpeedMultiplier,
                    slowAmount = 1f - MoveSpeedMultiplier.Value
                });
            }
        }

        public override StatusEffect CreateEffect(StatusEffectHandler statusEffectHandler, GameObject receiver, GameObject source)
        {
            return new SlowStatus(statusEffectHandler, receiver, source, this);
        }
    }
}