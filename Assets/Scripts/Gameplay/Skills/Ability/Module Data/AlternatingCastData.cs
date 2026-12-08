using System.Collections.Generic;
using UnityEngine;
using System;

namespace Zeke.Abilities.Modules
{
    [Serializable]
    public class AlternatingCastData : AbilityModuleData
    {
        [field: SerializeField] public AlternatingCast.TravelType TravelType { get; private set; } = AlternatingCast.TravelType.Ascending;
        [SerializeReference, SerializeReferenceDropdown] private List<AbilityModuleData> modules;

        public override string Key => "alternatingCast";

        public override void PopulateTokens(Dictionary<string, object> tokens)
        {
            base.PopulateTokens(tokens);

            for (int i = 0; i < modules.Count; i++)
            {
                AbilityModuleData child = modules[i];

                if (child == null) continue;

                Dictionary<string, object> childTokens = new Dictionary<string, object>();
                child.PopulateTokens(childTokens);
                tokens[child.Key] = childTokens;
            }
        }

        public override AbilityModule CreateModule()
        {
            List<AbilityModule> instanceModules = new List<AbilityModule>();

            for (int i = 0; i < modules.Count; i++)
            {
                instanceModules.Add(modules[i].CreateModule());
            }

            return new AlternatingCast(this, instanceModules);
        }
    }
}