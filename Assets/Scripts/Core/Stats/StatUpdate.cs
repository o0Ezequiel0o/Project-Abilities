namespace Zeke.Stats
{
    public readonly struct StatUpdate
    {
        public readonly float oldValue;

        public StatUpdate(float oldValue)
        {
            this.oldValue = oldValue;
        }
    }
}