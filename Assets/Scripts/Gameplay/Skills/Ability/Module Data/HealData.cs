using System;
using System.Collections.Generic;
using UnityEngine;
using Zeke.DamageSystem;
using Zeke.Stats;

namespace Zeke.Abilities.Modules
{
    [Serializable]
    public class HealData : AbilityModuleData
    {
        [field: SerializeField] public HealthType HealthType { get; private set; }
        [SerializeField] protected StatConfig amount;
        [field: SerializeField] public float ProcCoefficient { get; private set; }

        public override string Key => "heal";

        public override void PopulateTokens(Dictionary<string, object> tokens)
        {
            base.PopulateTokens(tokens);
            tokens["amount"] = amount;
            tokens["procCoefficient"] = ProcCoefficient;
        }

        public override AbilityModule CreateModule()
        {
            return new Heal(this, amount.Create());
        }
    }
}