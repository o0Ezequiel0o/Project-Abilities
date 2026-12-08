using UnityEngine;
using System;
using Zeke.Stats;
using System.Collections.Generic;

namespace Zeke.Abilities.Modules
{
    [Serializable]
    public class AreaHealData : HealData
    {
        [SerializeField] private Stat radius;
        [field: SerializeField] public LayerMask HitLayers { get; private set; }

        public override string Key => "areaHeal";

        public override void PopulateTokens(Dictionary<string, object> tokens)
        {
            base.PopulateTokens(tokens);
            tokens["radius"] = radius.Value;
            tokens["radiusPerLevel"] = radius.Increase;
        }

        public override AbilityModule CreateModule()
        {
            return new AreaHeal(this, amount.DeepCopy(), radius.DeepCopy());
        }
    }
}