using System;

namespace Zeke.Abilities.Modules.Stats
{
    [Serializable]
    public class GetMoveSpeedStatData : GetStatStrategyData
    {
        public override string Key => "moveSpeed";

        public override GetStatStrategy CreateStatStrategy()
        {
            return new GetMoveSpeedStat(this);
        }
    }
}