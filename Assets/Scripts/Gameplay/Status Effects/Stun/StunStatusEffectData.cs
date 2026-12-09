using UnityEngine;

namespace Zeke.StatusEffects
{
    [CreateAssetMenu(fileName = "Stun", menuName = "ScriptableObjects/Status Effects/Stun", order = 1)]
    public class StunStatusEffectData : StatusEffectData<StunStatusEffectData>
    {
        [field: SerializeField] public float Duration { private set; get; }

        public override string Description
        {
            get
            {
                return description.GetLocalizedString(new
                {
                    duration = Duration,
                });
            }
        }

        public override StatusEffect CreateEffect(StatusEffectHandler statusEffectHandler, GameObject receiver, GameObject source)
        {
            return new StunStatusEffect(statusEffectHandler, receiver, source, this);
        }
    }
}