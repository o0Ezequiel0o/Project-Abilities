using UnityEngine;
using System;
using Zeke.Stats;
using System.Collections.Generic;

namespace Zeke.Abilities.Modules
{
    [Serializable]
    public class CastWhileActiveData : AbilityModuleData
    {
        [SerializeField] private Stat inactiveLength;
        [SerializeField] private Stat activeLength;
        [field: SerializeField] public CastWhileActive.InternalLoopState StartState { get; private set; }
        [SerializeReferenceDropdown, SerializeReference] private AbilityModuleData module;

        public override string Key => "castWhileActive";

        public override void PopulateTokens(Dictionary<string, object> tokens)
        {
            base.PopulateTokens(tokens);
            tokens["inactiveLength"] = inactiveLength.Value;
            tokens["inactiveLengthPerLevel"] = inactiveLength.Increase;
            tokens["activeLength"] = activeLength.Value;
            tokens["activeLengthPerLevel"] = activeLength.Increase;

            if (module == null) return;

            Dictionary<string, object> childTokens = new Dictionary<string, object>();
            module.PopulateTokens(childTokens);
            tokens[module.Key] = childTokens;
        }

        public override AbilityModule CreateModule()
        {
            return new CastWhileActive(this, inactiveLength.DeepCopy(), activeLength.DeepCopy(), module.CreateModule());
        }
    }
}