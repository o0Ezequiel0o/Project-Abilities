using UnityEngine;
using System;

namespace Zeke.Abilities.Modules.Stats
{
    [Serializable]
    public class GetRechargeSpeedStatData : GetStatStrategyData
    {
        [field: SerializeField] public AbilityType AbilityType { get; private set; }

        public override string Key => "rechargeSpeed";

        public override GetStatStrategy CreateStatStrategy()
        {
            return new GetRechargeSpeedStat(this);
        }
    }
}
