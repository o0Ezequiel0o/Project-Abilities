using UnityEngine;
using System;
using System.Collections.Generic;

namespace Zeke.Abilities.Modules
{
    [Serializable]
    public class UpgradePassiveData : AbilityModuleData
    {
        [field: SerializeField] public PassiveData Passive { get; private set; }
        [field: SerializeField] public int Levels { get; private set; }

        public override string Key => "upgradePassive";

        public override void PopulateTokens(Dictionary<string, object> tokens)
        {
            base.PopulateTokens(tokens);
            tokens["levels"] = Levels;
        }

        public override AbilityModule CreateModule()
        {
            return new UpgradePassive(this);
        }
    }
}