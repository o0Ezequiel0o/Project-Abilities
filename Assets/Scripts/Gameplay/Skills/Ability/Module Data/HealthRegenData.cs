using UnityEngine;
using System;
using Zeke.Stats;
using System.Collections.Generic;

namespace Zeke.Abilities.Modules
{
    [Serializable]
    public class HealthRegenData : AbilityModuleData
    {
        [SerializeField] protected Stat amount;
        [SerializeField] protected Stat interval;
        [field: SerializeField] public float ProcCoefficient { get; private set; }

        public override string Key => "healthRegen";

        public override void PopulateTokens(Dictionary<string, object> tokens)
        {
            base.PopulateTokens(tokens);
            tokens["amount"] = amount.Value;
            tokens["amountPerLevel"] = amount.Increase;
            tokens["interval"] = interval.Value;
            tokens["intervalPerLevel"] = interval.Increase;
            tokens["procCoefficient"] = ProcCoefficient;
        }

        public override AbilityModule CreateModule()
        {
            return new HealthRegen(this, amount.DeepCopy(), interval.DeepCopy());
        }
    }
}