namespace Zeke.DamageSystem
{
    public readonly struct HealthHealedInfo
    {
        public readonly HealthLayer health;
        public readonly float healed;

        public HealthHealedInfo(HealthLayer health, float healed)
        {
            this.health = health;
            this.healed = healed;
        }
    }
}