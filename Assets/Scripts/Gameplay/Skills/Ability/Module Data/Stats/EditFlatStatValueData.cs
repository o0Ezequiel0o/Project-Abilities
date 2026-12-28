using UnityEngine;
using System;
using Zeke.Stats;
using System.Collections.Generic;

namespace Zeke.Abilities.Modules.Stats
{
    [Serializable]
    public class EditFlatStatValueData : AbilityModuleData
    {
        [field: SerializeField] public bool Permanent { get; private set; }  = false;
        [SerializeField] private StatConfig amount;
        [SerializeReferenceDropdown, SerializeReference] private GetStatStrategyData stat;

        public override string Key => "editFlatStatValue";

        public override void PopulateTokens(Dictionary<string, object> tokens)
        {
            base.PopulateTokens(tokens);
            Dictionary<string, object> groupTokens = new Dictionary<string, object>();
            groupTokens["amount"] = amount;
            tokens[stat.Key] = groupTokens;
        }

        public override AbilityModule CreateModule()
        {
            return new EditFlatStatValue(this, stat.CreateStatStrategy(), amount.Create());
        }
    }
}