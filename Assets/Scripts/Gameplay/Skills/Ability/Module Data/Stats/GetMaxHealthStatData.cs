using System;

namespace Zeke.Abilities.Modules.Stats
{
    [Serializable]
    public class GetMaxHealthStatData : GetStatStrategyData
    {
        public override string Key => "maxHealth";

        public override GetStatStrategy CreateStatStrategy()
        {
            return new GetMaxHealthStat(this);
        }
    }
}