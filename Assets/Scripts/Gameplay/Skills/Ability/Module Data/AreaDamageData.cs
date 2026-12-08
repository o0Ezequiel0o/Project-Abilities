using UnityEngine;
using System;
using Zeke.Stats;
using System.Collections.Generic;

namespace Zeke.Abilities.Modules
{
    [Serializable]
    public class AreaDamageData : AbilityModuleData
    {
        [SerializeField] private Stat radius;
        [SerializeField] private Stat damage;

        [field: SerializeField] public float Knockback { get; private set; }
        [field: SerializeField] public LayerMask HitLayers { get; private set; }

        [field: Space]

        [field: SerializeField] public float ArmorPenetration { get; private set; } = 0f;
        [field: SerializeField] public float ProcCoefficient { get; private set; } = 1f;

        public override string Key => "areaDamage";

        public override void PopulateTokens(Dictionary<string, object> tokens)
        {
            base.PopulateTokens(tokens);
            tokens["radius"] = radius;
            tokens["radiusPerLevel"] = radius.Increase;
            tokens["damage"] = damage;
            tokens["damagePerLevel"] = damage.Increase;
            tokens["knockback"] = Knockback;
            tokens["armorPenetration"] = ArmorPenetration;
            tokens["procCoefficient"] = ProcCoefficient;
        }

        public override AbilityModule CreateModule()
        {
            return new AreaDamage(this, radius.DeepCopy(), damage.DeepCopy());
        }
    }
}