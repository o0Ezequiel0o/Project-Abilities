using System;

namespace Zeke.DamageSystem
{
    [Serializable]
    public class HealthBehaviour : IHealthBehaviour
    {
        private Health health;

        public HealthType Type { get; private set; }

        public IHealthBehaviour Create() => new HealthBehaviour();

        public void Initialize(HealthType type, Health health, Damageable _)
        {
            Type = type;
            this.health = health;
        }

        public bool UpdateRegen(float delta)
        {
            float oldCurrent = health.Current;
            health.Current += health.Regen.Value * delta;
            return health.Current != oldCurrent;
        }
    }
}