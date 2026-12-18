using System;

namespace Zeke.DamageSystem
{
    [Serializable]
    public class ShieldBehaviour : IHealthBehaviour
    {
        private HealthLayer health;

        public HealthType Type { get; private set; }

        private Damageable damageable;

        public IHealthBehaviour Create() => new ShieldBehaviour();

        public void Initialize(HealthType type, HealthLayer health, Damageable damageable)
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