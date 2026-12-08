using UnityEngine;
using System;
using Zeke.Stats;
using System.Collections.Generic;

namespace Zeke.Abilities.Modules
{
    [Serializable]
    public class AreaGiveStatusEffectData : GiveStatusEffectData
    {
        [SerializeField] private Stat radius;
        [field: SerializeField] public LayerMask HitLayers { get; private set; }
        [field: SerializeField] public AreaGiveStatusEffect.TargetingType Targeting { get; private set; }

        public override string Key => "areaGiveStatusEffect";

        public override void PopulateTokens(Dictionary<string, object> tokens)
        {
            base.PopulateTokens(tokens);
            tokens["radius"] = radius.Value;
            tokens["radiusPerLevel"] = radius.Increase;
        }

        public override AbilityModule CreateModule()
        {
            return new AreaGiveStatusEffect(this, stacks.DeepCopy(), radius.DeepCopy());
        }
    }
}