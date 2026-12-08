using UnityEngine;
using System;
using System.Collections.Generic;
using Zeke.Abilities.Localization;

namespace Zeke.Abilities.Modules
{
    [Serializable]
    public class UpgradeAbilityData : AbilityModuleData
    {
        [field: SerializeField] public AbilityType AbilityType { get; private set; }
        [field: SerializeField] public int Levels { get; private set; }

        public override string Key => "upgradeAbility";

        public override void PopulateTokens(Dictionary<string, object> tokens)
        {
            base.PopulateTokens(tokens);
            tokens["abilityType"] = AbilityType.GetLocalizedName();
            tokens["levels"] = Levels;
        }

        public override AbilityModule CreateModule()
        {
            return new UpgradeAbility(this);
        }
    }
}