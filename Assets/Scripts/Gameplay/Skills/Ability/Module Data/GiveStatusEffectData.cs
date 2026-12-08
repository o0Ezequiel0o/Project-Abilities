using UnityEngine;
using System;
using Zeke.Stats;
using Zeke.StatusEffects;
using System.Collections.Generic;

namespace Zeke.Abilities.Modules
{
    [Serializable]
    public class GiveStatusEffectData : AbilityModuleData
    {
        [field: SerializeField] public StatusEffectData StatusEffect { get; private set; }
        [SerializeField] protected Stat stacks;

        public override string Key => "giveStatusEffect";

        public override void PopulateTokens(Dictionary<string, object> tokens)
        {
            base.PopulateTokens(tokens);
            //TODO: Status effect localized name.
            tokens["stacks"] = stacks.Value;
            tokens["stackPerLevel"] = stacks.Increase;
        }

        public override AbilityModule CreateModule()
        {
            return new GiveStatusEffect(this, stacks.DeepCopy());
        }
    }
}