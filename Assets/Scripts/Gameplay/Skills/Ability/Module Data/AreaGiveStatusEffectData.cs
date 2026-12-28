using UnityEngine;
using System;
using Zeke.Stats;
using System.Collections.Generic;

namespace Zeke.Abilities.Modules
{
    [Serializable]
    public class AreaGiveStatusEffectData : GiveStatusEffectData
    {
        [SerializeField] private StatConfig radius;
        [field: SerializeField] public LayerMask HitLayers { get; private set; }
        [field: SerializeField] public AreaGiveStatusEffect.TargetingType Targeting { get; private set; }

        public override string Key => "areaGiveStatusEffect";

        public override void PopulateTokens(Dictionary<string, object> tokens)
        {
            base.PopulateTokens(tokens);
            tokens["radius"] = radius;
        }

        public override AbilityModule CreateModule()
        {
            return new AreaGiveStatusEffect(this, stacks.Create(), radius.Create());
        }
    }
}