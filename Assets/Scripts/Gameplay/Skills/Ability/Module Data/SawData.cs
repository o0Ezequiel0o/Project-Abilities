using UnityEngine;
using System;
using Zeke.Stats;
using Zeke.StatusEffects;
using System.Collections.Generic;

namespace Zeke.Abilities.Modules
{
    [Serializable]
    public class SawData : AbilityModuleData
    {
        [field: SerializeField] public GameObject Prefab { get; private set; }
        [field: SerializeField] public float CastDistance { get; private set; }
        [field: SerializeField] public float DamageRadius { get; private set; }

        [field: Space]

        [field: SerializeField] public float ProcCoefficient { get; private set; }
        [field: SerializeField] public float ArmorPenetration { get; private set; }

        [field: Space]

        [field: SerializeField] public LayerMask HitLayers { get; private set; }
        [field: SerializeField] public LayerMask BlockLayers { get; private set; }

        [Space]

        [SerializeField] private StatConfig damage;
        [SerializeField] private StatConfig damageCooldown;

        [field: Space]

        [field: SerializeField] public StatusEffectData Effect { get; private set; }
        [field: SerializeField] public int EffectProcChance { get; private set; }

        public override string Key => "saw";

        public override void PopulateTokens(Dictionary<string, object> tokens)
        {
            base.PopulateTokens(tokens);
            tokens["damageRadius"] = DamageRadius;
            tokens["procCoefficient"] = ProcCoefficient;
            tokens["armorPenetration"] = ArmorPenetration;
            tokens["damage"] = damage;
            tokens["damageCooldown"] = damageCooldown;
            tokens["effectProcChance"] = EffectProcChance;
        }

        public override AbilityModule CreateModule()
        {
            return new Saw(this, damage.Create(), damageCooldown.Create());
        }
    }
}