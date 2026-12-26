namespace Zeke.DamageSystem
{
    public readonly struct HealthHealedInfo
    {
        public readonly HealthLayer layer;
        public readonly float healed;

        public HealthHealedInfo(HealthLayer layer, float healed)
        {
            this.layer = layer;
            this.healed = healed;
        }
    }
}