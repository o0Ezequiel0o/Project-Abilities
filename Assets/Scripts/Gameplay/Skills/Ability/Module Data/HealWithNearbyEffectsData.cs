using System.Collections.Generic;
using UnityEngine;
using System;
using Zeke.Stats;
using Zeke.StatusEffects;

namespace Zeke.Abilities.Modules
{
    [Serializable]
    public class HealWithNearbyEffectsData : AbilityModuleData
    {
        [field: SerializeField] public LayerMask HitLayers { get; private set; }
        [field: SerializeField] public bool ConsumesEffects { get; private set; } = true;
        [field: SerializeField] public List<StatusEffectData> Effects { get; private set; }

        [Space]

        [SerializeField] private Stat healingPerStack;
        [field: SerializeField] public float ProcCoefficient { get; private set; }
        [SerializeField] private Stat radius;

        public override string Key => "healWithNearbyEffects";

        public override void PopulateTokens(Dictionary<string, object> tokens)
        {
            base.PopulateTokens(tokens);
            tokens["healingPerStack"] = healingPerStack.Value;
            tokens["healingPerStackPerLevel"] = healingPerStack.Increase;
            tokens["procCoefficient"] = ProcCoefficient;
            tokens["radius"] = radius.Value;
            tokens["radiusPerLevel"] = radius.Increase;
        }

        public override AbilityModule CreateModule()
        {
            return new HealWithNearbyEffects(this, healingPerStack.DeepCopy(), radius.DeepCopy());
        }
    }
}