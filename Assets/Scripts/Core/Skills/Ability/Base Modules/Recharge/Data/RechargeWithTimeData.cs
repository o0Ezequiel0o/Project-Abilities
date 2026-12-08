using System;
using System.Collections.Generic;

namespace Zeke.Abilities.Modules
{
    [Serializable]
    public class RechargeWithTimeData : RechargeTypeData
    {
        public override void PopulateTokens(Dictionary<string, object> tokens)
        {
            base.PopulateTokens(tokens);
        }

        public override RechargeType CreateRechargeTypeModule()
        {
            return new RechargeWithTime();
        }
    }
}