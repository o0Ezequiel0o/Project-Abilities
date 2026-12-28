using System;
using System.Collections.Generic;
using UnityEngine;
using Zeke.DamageSystem;
using Zeke.Stats;

namespace Zeke.Abilities.Modules
{
    [Serializable]
    public class HealthRegenData : AbilityModuleData
    {
        [field: SerializeField] public HealthType HealthType { get; private set; }
        [SerializeField] protected StatConfig amount;
        [SerializeField] protected StatConfig interval;
        [field: SerializeField] public float ProcCoefficient { get; private set; }

        public override string Key => "healthRegen";

        public override void PopulateTokens(Dictionary<string, object> tokens)
        {
            base.PopulateTokens(tokens);
            tokens["amount"] = amount;
            tokens["interval"] = interval;
            tokens["procCoefficient"] = ProcCoefficient;
        }

        public override AbilityModule CreateModule()
        {
            return new HealthRegen(this, amount.Create(), interval.Create());
        }
    }
}