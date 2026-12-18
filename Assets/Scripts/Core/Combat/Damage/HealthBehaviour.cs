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

    [Serializable]
    public class ShieldBehaviour : IHealthBehaviour
    {
        private Health health;

        public HealthType Type { get; private set; }

        private Damageable damageable;

        public IHealthBehaviour Create() => new ShieldBehaviour();

        public void Initialize(HealthType type, Health health, Damageable damageable)
        {
            Type = type;
            this.health = health;
            this.damageable = damageable;
        }

        public bool UpdateRegen(float delta)
        {
            if (damageable.CurrentHealth == damageable.Health.Max.Value)
            {
                float oldCurrent = health.Current;
                health.Current += health.Regen.Value * delta;
                return health.Current != oldCurrent;
            }

            return false;
        }
    }
}