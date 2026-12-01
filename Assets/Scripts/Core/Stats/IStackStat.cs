namespace Zeke.Stats
{
    public partial interface IStackStat
    {
        public float GetValue(int stacks);

        public bool IsHigher(IStackStat stat, int stacks)
        {
            return GetValue(stacks) > stat.GetValue(stacks);
        }

        public bool IsLower(IStackStat stat, int stacks)
        {
            return !IsHigher(stat, stacks);
        }
    }
}