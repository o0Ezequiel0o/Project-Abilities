using System;

namespace Zeke.Abilities.Modules.Stats
{
    [Serializable]
    public class GetArmorStatData : GetStatStrategyData
    {
        public override string Key => "armor";

        public override GetStatStrategy CreateStatStrategy()
        {
            return new GetArmorStat(this);
        }
    }
}