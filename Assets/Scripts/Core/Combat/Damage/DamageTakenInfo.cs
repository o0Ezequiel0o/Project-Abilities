namespace Zeke.DamageSystem
{
    public readonly struct DamageTakenInfo
    {
        public readonly HealthLayer layer;
        public readonly float damage;
        public readonly bool emptied;

        public DamageTakenInfo(HealthLayer health, float damage, bool emptied)
        {
            this.layer = health;
            this.damage = damage;
            this.emptied = emptied;
        }
    }
}