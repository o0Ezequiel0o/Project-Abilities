using UnityEngine;
using System;
using Zeke.Stats;
using System.Collections.Generic;

namespace Zeke.Abilities.Modules
{
    [Serializable]
    public class RechargeWithDistanceData : RechargeTypeData
    {
        [field: SerializeField] public ValueType ValueType { get; private set; }
        [SerializeField] private StatConfig amount;
        [SerializeField] private StatConfig distanceForAmount;

        public override void PopulateTokens(Dictionary<string, object> tokens)
        {
            base.PopulateTokens(tokens);
            tokens["amount"] = amount;
            tokens["distanceForAmount"] = distanceForAmount;
        }

        public override RechargeType CreateRechargeTypeModule()
        {
            return new RechargeWithDistance(this, amount.Create(), distanceForAmount.Create());
        }
    }
}