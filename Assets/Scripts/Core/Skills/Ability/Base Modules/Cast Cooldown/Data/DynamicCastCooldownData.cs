using UnityEngine;
using System;
using Zeke.Stats;
using System.Collections.Generic;

namespace Zeke.Abilities.Modules
{
    [Serializable]
    public class DynamicCastCooldownData : AbilityModuleData
    {
        [SerializeField] private StatConfig cooldown = new StatConfig(0.05f, 0f, 0f, float.PositiveInfinity);

        public override string Key => "dynamicCastCooldown";

        public override void PopulateTokens(Dictionary<string, object> tokens)
        {
            base.PopulateTokens(tokens);
            tokens["cooldown"] = cooldown.Value;
        }

        public override AbilityModule CreateModule()
        {
            return new DynamicCastCooldown(this, cooldown.Create());
        }
    }
}