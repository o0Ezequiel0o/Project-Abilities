using UnityEngine;
using System;
using Zeke.Stats;
using System.Collections.Generic;

namespace Zeke.Abilities.Modules
{
    [Serializable]
    public class ModuleTemplateData : AbilityModuleData
    {
        [SerializeField] private Stat value;

        public override string Key => "moduleTemplate";

        public override void PopulateTokens(Dictionary<string, object> tokens)
        {
            base.PopulateTokens(tokens);
            tokens["value"] = value.Value;
            tokens["valuePerLevel"] = value.Increase;
        }

        public override AbilityModule CreateModule()
        {
            return new ModuleTemplate(this, value.DeepCopy());
        }
    }
}