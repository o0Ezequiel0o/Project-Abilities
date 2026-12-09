using System;

namespace Zeke.Abilities.Modules.Stats
{
    [Serializable]
    public class GetHealthRegenStatData : GetStatStrategyData
    {
        public override string Key => "healthRegen";

        public override GetStatStrategy CreateStatStrategy()
        {
            return new GetHealthRegenStat(this);
        }
    }
}