using System;
using System.Collections.Generic;

namespace Zeke.Abilities.Modules
{
    [Serializable]
    public abstract class RechargeTypeData
    {
        public virtual void PopulateTokens(Dictionary<string, object> tokens) { }

        public abstract RechargeType CreateRechargeTypeModule();
    }
}