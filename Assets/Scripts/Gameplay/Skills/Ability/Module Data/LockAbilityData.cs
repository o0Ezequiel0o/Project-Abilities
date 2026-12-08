using UnityEngine;
using System;
using System.Collections.Generic;
using Zeke.Abilities.Localization;

namespace Zeke.Abilities.Modules
{
    [Serializable]
    public class LockAbilityData : AbilityModuleData
    {
        [field: SerializeField] public AbilityType AbilityType { get; private set; }

        public override string Key => "lockAbility";

        public override void PopulateTokens(Dictionary<string, object> tokens)
        {
            base.PopulateTokens(tokens);
            tokens["abilityType"] = AbilityType.GetLocalizedName();
        }

        public override AbilityModule CreateModule()
        {
            return new LockAbility(this);
        }
    }
}