using UnityEngine;
using System;
using Zeke.Stats;
using System.Collections.Generic;

namespace Zeke.Abilities.Modules
{
    [Serializable]
    public class BasicAttackData : AbilityModuleData
    {
        [SerializeField] private Stat damage;
        [field: SerializeField] public float ArmorPenetration { get; private set; }
        [field: SerializeField] public float ProcCoefficient { get; private set; }
        [field: SerializeField] public float Knockback { get; private set; }

        [Space]

        [SerializeReferenceDropdown, SerializeReference] private OverlapShape shape;
        [field: SerializeField] public LayerMask HitLayers { get; private set; }
        [field: SerializeField] public float CastOffset { get; private set; }
        [field: SerializeField] public bool CastAtSourceCenter { get; private set; }

        public override string Key => "basicAttack";

        public override void PopulateTokens(Dictionary<string, object> tokens)
        {
            base.PopulateTokens(tokens);
            tokens["damage"] = damage.Value;
            tokens["damagePerLevel"] = damage.Increase;
            tokens["armorPenetration"] = ArmorPenetration;
            tokens["procCoefficient"] = ProcCoefficient;
            tokens["knockback"] = Knockback;
            shape?.PopulateTokens(tokens);
            tokens["castOffset"] = CastOffset;
        }

        public override AbilityModule CreateModule()
        {
            return new BasicAttack(this, damage.DeepCopy(), shape.DeepCopy());
        }
    }
}