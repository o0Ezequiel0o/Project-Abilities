using UnityEngine;
using System;
using Zeke.Stats;
using System.Collections.Generic;

namespace Zeke.Abilities.Modules
{
    [Serializable]
    public class HealData : AbilityModuleData
    {
        [SerializeField] protected Stat amount;
        [field: SerializeField] public float ProcCoefficient { get; private set; }

        public override string Key => "heal";

        public override void PopulateTokens(Dictionary<string, object> tokens)
        {
            base.PopulateTokens(tokens);
            tokens["amount"] = amount.Value;
            tokens["amountPerLevel"] = amount.Increase;
            tokens["procCoefficient"] = ProcCoefficient;
        }

        public override AbilityModule CreateModule()
        {
            return new Heal(this, amount.DeepCopy());
        }
    }
}