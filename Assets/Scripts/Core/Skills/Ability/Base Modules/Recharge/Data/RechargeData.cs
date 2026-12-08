using System;
using System.Collections.Generic;
using UnityEngine;

namespace Zeke.Abilities.Modules
{
    [Serializable]
    public class RechargeData : AbilityModuleData
    {
        [field: SerializeField] public Recharge.UpdateMode UpdateMode { get; private set; }

        public override string Key => "rechargeData";

        [SerializeReferenceDropdown, SerializeReference] private RechargeTypeData type = new RechargeWithTimeData();

        public override void PopulateTokens(Dictionary<string, object> tokens)
        {
            base.PopulateTokens(tokens);
            type?.PopulateTokens(tokens);
        }

        public override AbilityModule CreateModule()
        {
            return new Recharge(this, type.CreateRechargeTypeModule());
        }
    }
}