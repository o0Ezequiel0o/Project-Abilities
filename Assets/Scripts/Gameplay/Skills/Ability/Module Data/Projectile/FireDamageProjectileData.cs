using UnityEngine;
using System;
using Zeke.Projectiles;
using Zeke.Stats;
using System.Collections.Generic;

namespace Zeke.Abilities.Modules.Projectiles
{
    [Serializable]
    public abstract class FireDamageProjectileData<T> : FireProjectileTypeData where T : DamageProjectileBase
    {
        [field: SerializeField] public T Prefab { get; private set; }

        [field: Space]

        [field: SerializeField] protected StatConfig Damage { get; private set; }
        [field: SerializeField] protected StatConfig Pierce { get; private set; } = new StatConfig(0f, 0f, -1, float.PositiveInfinity);
        [field: SerializeField] public float ArmorPenetration { get; private set; } = 0f;
        [field: SerializeField] public float ProcCoefficient { get; private set; } = 1f;
        [field: SerializeField] public float Knockback { get; private set; } = 1f;

        public override void PopulateTokens(Dictionary<string, object> tokens)
        {
            tokens["damage"] = Damage;
            tokens["pierce"] = Pierce;
            tokens["armorPenetration"] = ArmorPenetration;
            tokens["procCoefficient"] = ProcCoefficient;
            tokens["knockback"] = Knockback;
        }
    }
}