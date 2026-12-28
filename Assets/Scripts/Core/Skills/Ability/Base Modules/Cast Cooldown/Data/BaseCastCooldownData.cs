using System.Collections.Generic;
using UnityEngine;
using Zeke.Stats;
using System;

namespace Zeke.Abilities.Modules
{
    [Serializable]
    public class BaseCastCooldownData : AbilityModuleData
    {
        [SerializeField] private StatConfig cooldown = new StatConfig(0.05f, 0f, 0f, float.PositiveInfinity);

        public override string Key => "baseCastCooldown";

        public override void PopulateTokens(Dictionary<string, object> tokens)
        {
            base.PopulateTokens(tokens);
            tokens["cooldown"] = cooldown.Value;
        }

        public override AbilityModule CreateModule()
        {
            return new BaseCastCooldown(this, cooldown.Create());
        }
    }
}