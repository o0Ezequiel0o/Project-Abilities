namespace Zeke.DamageSystem
{
    public readonly struct DamageTakenInfo
    {
        public readonly HealthLayer health;
        public readonly float damage;
        public readonly bool emptied;

        public DamageTakenInfo(HealthLayer health, float damage, bool emptied)
        {
            this.health = health;
            this.damage = damage;
            this.emptied = emptied;
        }
    }
}