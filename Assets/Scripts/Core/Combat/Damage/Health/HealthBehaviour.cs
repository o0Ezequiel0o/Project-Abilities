using System;

namespace Zeke.DamageSystem
{
    [Serializable]
    public class HealthBehaviour : IHealthBehaviour
    {
        private HealthLayer health;

        public HealthType Type { get; private set; }

        public IHealthBehaviour Create() => new HealthBehaviour();

        public void Initialize(HealthType type, HealthLayer health, Damageable _)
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