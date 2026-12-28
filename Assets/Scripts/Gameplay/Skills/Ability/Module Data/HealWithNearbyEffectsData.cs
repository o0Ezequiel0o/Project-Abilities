using System;
using System.Collections.Generic;
using UnityEngine;
using Zeke.DamageSystem;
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

        [field: Space]

        [field: SerializeField] public HealthType HealthType { get; private set; }
        [SerializeField] private StatConfig healingPerStack;
        [field: SerializeField] public float ProcCoefficient { get; private set; }
        [SerializeField] private StatConfig radius;

        public override string Key => "healWithNearbyEffects";

        public override void PopulateTokens(Dictionary<string, object> tokens)
        {
            base.PopulateTokens(tokens);
            tokens["healingPerStack"] = healingPerStack;
            tokens["procCoefficient"] = ProcCoefficient;
            tokens["radius"] = radius;
        }

        public override AbilityModule CreateModule()
        {
            return new HealWithNearbyEffects(this, healingPerStack.Create(), radius.Create());
        }
    }
}