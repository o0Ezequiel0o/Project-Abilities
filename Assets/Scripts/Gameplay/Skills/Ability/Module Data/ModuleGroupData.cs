using System.Collections.Generic;
using UnityEngine;
using System;

namespace Zeke.Abilities.Modules
{
    [Serializable]
    public class ModuleGroupData : AbilityModuleData
    {
        [SerializeReference, SerializeReferenceDropdown] private List<AbilityModuleData> modules;

        public override string Key => "moduleGroup";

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

            return new ModuleGroup(this, instanceModules);
        }
    }
}