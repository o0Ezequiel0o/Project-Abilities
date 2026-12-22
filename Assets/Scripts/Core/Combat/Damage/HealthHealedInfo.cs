namespace Zeke.DamageSystem
{
    public readonly struct HealthHealedInfo
    {
        public readonly HealthLayer layer;
        public readonly float healed;

        public HealthHealedInfo(HealthLayer health, float healed)
        {
            this.layer = health;
            this.healed = healed;
        }
    }
}