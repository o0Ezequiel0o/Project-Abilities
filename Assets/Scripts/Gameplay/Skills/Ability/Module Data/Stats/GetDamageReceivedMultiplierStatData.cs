using System;

namespace Zeke.Abilities.Modules.Stats
{
    [Serializable]
    public class GetDamageReceivedMultiplierStatData : GetStatStrategyData
    {
        public override string Key => "damageReceived";

        public override GetStatStrategy CreateStatStrategy()
        {
            return new GetDamageReceivedMultiplierStat(this);
        }
    }
}