namespace Zeke.Abilities
{
    public readonly struct ChargeInfo
    {
        public readonly IAbility ability;

        public readonly int previousCharges;
        public readonly int currentCharges;

        public readonly int newCharges;

        public ChargeInfo(IAbility ability, int previousCharges, int currentCharges, int newCharges)
        {
            this.ability = ability;

            this.previousCharges = previousCharges;
            this.currentCharges = currentCharges;
            this.newCharges = newCharges;
        }
    }
}