using UnityEngine;

namespace Zeke.StatusEffects
{
    [CreateAssetMenu(fileName = "Shock", menuName = "ScriptableObjects/Status Effects/Shock", order = 1)]
    public class ShockStatusData : StatusEffectData<ShockStatusData>
    {
        [field: SerializeField] public float Duration { get; private set; } = 5f;

        [Space]

        [SerializeField] private float moveSpeedMultiplier;
        [SerializeField] private float aimSpeedMultiplier;

        public float MoveSpeedMultiplier => moveSpeedMultiplier;
        public float AimSpeedMultiplier => aimSpeedMultiplier;

        public override string Description
        {
            get
            {
                return description.GetLocalizedString(new
                {
                    duration = Duration,
                    moveSpeedMultiplier = MoveSpeedMultiplier,
                    aimSpeedMultiplier = AimSpeedMultiplier
                });
            }
        }

        public override StatusEffect CreateEffect(StatusEffectHandler statusEffectHandler, GameObject receiver, GameObject source)
        {
            return new ShockStatus(statusEffectHandler, receiver, source, this, moveSpeedMultiplier, aimSpeedMultiplier);
        }
    }
}