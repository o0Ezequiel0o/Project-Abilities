namespace Zeke.Abilities
{
    public readonly struct AbilityOverrideInfo
    {
        public readonly IAbility overrideAbility;
        public readonly IAbility overridenAbility;

        public readonly bool overridenRemoved;

        public AbilityOverrideInfo(IAbility overrideAbility, IAbility overridenAbility, bool overridenRemoved)
        {
            this.overrideAbility = overrideAbility;
            this.overridenAbility = overridenAbility;

            this.overridenRemoved = overridenRemoved;
        }
    }
}