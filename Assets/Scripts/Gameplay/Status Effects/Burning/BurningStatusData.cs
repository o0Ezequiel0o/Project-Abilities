using UnityEngine;

namespace Zeke.StatusEffects
{
    [CreateAssetMenu(fileName = "Burning", menuName = "ScriptableObjects/Status Effects/Burning", order = 1)]
    public class BurningStatusData : StatusEffectData<BurningStatusData>
    {
        [field: Header("Visual")]
        [field: SerializeField] public ParticleController Particles { get; private set; }
        [field: SerializeField] public ParticleController TrailParticles { get; private set; }
        [field: Header("Damage")]
        [field: SerializeField] public int Damage { private set; get; }
        [field: Space]
        [field: SerializeField] public float TickTime { private set; get; }
        [field: SerializeField] public int Ticks { private set; get; }

        [field: Header("Damage Increase")]
        [field: SerializeField] public int StacksRequired { get; private set; }
        [field: SerializeField] public float IncreasePerStacksRequired { get; private set; }

        public override string Description
        {
            get
            {
                return description.GetLocalizedString(new
                {
                    damage = Damage,
                    tickTime = TickTime,
                    ticks = Ticks,
                    stacksRequired = StacksRequired,
                    increasePerStacksRequired = IncreasePerStacksRequired,
                });
            }
        }

        public override StatusEffect CreateEffect(StatusEffectHandler statusEffectHandler, GameObject receiver, GameObject source)
        {
            return new BurningStatus(statusEffectHandler, receiver, source, this);
        }
    }
}