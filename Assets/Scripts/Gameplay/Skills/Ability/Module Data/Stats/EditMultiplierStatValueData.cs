using System;
using System.Collections.Generic;
using UnityEngine;
using Zeke.Stats;

namespace Zeke.Abilities.Modules.Stats
{
    [Serializable]
    public class EditMultiplierStatValueData : AbilityModuleData
    {
        [field: SerializeField] public bool Permanent { get; private set; } = false;
        [SerializeField] private StatConfig amount;
        [SerializeReferenceDropdown, SerializeReference] private GetStatStrategyData stat;

        public override string Key => "editMultiplierStatValue";

        public override void PopulateTokens(Dictionary<string, object> tokens)
        {
            base.PopulateTokens(tokens);
            Dictionary<string, object> groupTokens = new Dictionary<string, object>();
            groupTokens["amount"] = amount;
            tokens[stat.Key] = groupTokens;
        }

        public override AbilityModule CreateModule()
        {
            return new EditMultiplierStatValue(this, stat.CreateStatStrategy(), amount.Create());
        }
    }
}