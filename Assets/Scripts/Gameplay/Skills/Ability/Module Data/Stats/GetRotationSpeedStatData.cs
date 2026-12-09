using System;

namespace Zeke.Abilities.Modules.Stats
{
    [Serializable]
    public class GetRotationSpeedStatData : GetStatStrategyData
    {
        public override string Key => "rotationSpeed";

        public override GetStatStrategy CreateStatStrategy()
        {
            return new GetRotationSpeedStat(this);
        }
    }
}