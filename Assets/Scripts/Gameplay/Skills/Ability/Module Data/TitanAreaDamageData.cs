using UnityEngine;
using System;
using Zeke.Stats;
using System.Collections.Generic;

namespace Zeke.Abilities.Modules
{
    [Serializable]
    public class TitanAreaDamageData : AbilityModuleData
    {
        [SerializeField] private Stat radius;
        [SerializeField] private Stat damage;

        [field: Space]

        [field: SerializeField] public float ArmorPenetration { get; private set; } = 0f;
        [field: SerializeField] public float ProcCoefficient { get; private set; } = 1f;

        [Header("Health based damage boost")]
        [SerializeField] private Stat healthPercentageDamageBoost;

        [field: Space]

        [field: SerializeField] public float Knockback { get; private set; }
        [field: SerializeField] public LayerMask HitLayers { get; private set; }

        public override string Key => "titanAreaDamage";

        public override void PopulateTokens(Dictionary<string, object> tokens)
        {
            base.PopulateTokens(tokens);
            tokens["radius"] = radius;
            tokens["damage"] = damage;
            tokens["armorPenetration"] = ArmorPenetration;
            tokens["procCoefficient"] = ProcCoefficient;
            tokens["healthPercentageDamageBoost"] = healthPercentageDamageBoost;
            tokens["knockback"] = Knockback;
        }

        public override AbilityModule CreateModule()
        {
            return new TitanAreaDamage(this, radius.DeepCopy(), damage.DeepCopy(), healthPercentageDamageBoost.DeepCopy());
        }
    }
}