namespace Zeke.DamageSystem
{
    public readonly struct HealthHealedInfo
    {
        public readonly Health health;
        public readonly float healed;

        public HealthHealedInfo(Health health, float healed)
        {
            this.health = health;
            this.healed = healed;
        }
    }
}