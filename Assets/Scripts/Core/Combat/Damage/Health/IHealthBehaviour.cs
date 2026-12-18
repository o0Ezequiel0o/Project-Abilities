namespace Zeke.DamageSystem
{
    public interface IHealthBehaviour
    {
        public IHealthBehaviour Create();

        public void Initialize(HealthType type, HealthLayer health, Damageable damageable);

        public bool UpdateRegen(float delta);
    }
}