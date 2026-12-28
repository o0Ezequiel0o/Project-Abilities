using UnityEngine;
using System;
using Zeke.Stats;
using System.Collections.Generic;

namespace Zeke.Abilities.Modules
{
    [Serializable]
    public class CastWhileActiveData : AbilityModuleData
    {
        [SerializeField] private StatConfig inactiveLength;
        [SerializeField] private StatConfig activeLength;
        [field: SerializeField] public CastWhileActive.InternalLoopState StartState { get; private set; }
        [SerializeReferenceDropdown, SerializeReference] private AbilityModuleData module;

        public override string Key => "castWhileActive";

        public override void PopulateTokens(Dictionary<string, object> tokens)
        {
            base.PopulateTokens(tokens);
            tokens["inactiveLength"] = inactiveLength;
            tokens["activeLength"] = activeLength;

            if (module == null) return;

            Dictionary<string, object> childTokens = new Dictionary<string, object>();
            module.PopulateTokens(childTokens);
            tokens[module.Key] = childTokens;
        }

        public override AbilityModule CreateModule()
        {
            return new CastWhileActive(this, inactiveLength.Create(), activeLength.Create(), module.CreateModule());
        }
    }
}