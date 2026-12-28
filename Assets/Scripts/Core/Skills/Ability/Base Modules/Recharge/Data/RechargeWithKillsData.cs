using UnityEngine;
using System;
using Zeke.Stats;
using System.Collections.Generic;

namespace Zeke.Abilities.Modules
{
    [Serializable]
    public class RechargeWithKillsData : RechargeTypeData
    {
        [field: SerializeField] public ValueType ValueType { get; private set; }
        [SerializeField] private StatConfig amount;

        public override void PopulateTokens(Dictionary<string, object> tokens)
        {
            base.PopulateTokens(tokens);
            tokens["amount"] = amount;
        }

        public override RechargeType CreateRechargeTypeModule()
        {
            return new RechargeWithKills(this, amount.Create());
        }
    }
}