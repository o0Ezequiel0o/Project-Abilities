using UnityEngine;
using System;
using Zeke.Projectiles;
using Zeke.Stats;
using System.Collections.Generic;

namespace Zeke.Abilities.Modules
{
    [Serializable]
    public class SpawnHomingOrbsData : AbilityModuleData
    {
        [field: Header("Spawning")]
        [field: SerializeField] public HomingOrbProjectile Prefab { get; private set; }
        [field: SerializeField] public float Distance { get; private set; }
        [field: SerializeField] public float SpinSpeed { get; private set; }

        [field: Header("Homing Orbs")]
        [SerializeField] protected StatConfig amount;
        [SerializeField] protected StatConfig maxRange;
        [SerializeField] protected StatConfig pierce;
        [SerializeField] protected StatConfig damage;
        [SerializeField] protected StatConfig fireCooldown;

        [field: Space]

        [field: SerializeField] public float ArmorPenetration { get; private set; } = 0f;
        [field: SerializeField] public float ProcCoefficient { get; private set; } = 1f;
        [field: SerializeField] public float Knockback { get; private set; } = 1f;

        [field: Header("Targeting")]
        [field: SerializeField] public float DetectRadius { get; private set; }
        [field: SerializeField] public LayerMask HitLayers { get; private set; }
        [field: SerializeField] public LayerMask BlockLayers { get; private set; }

        [field: Header("Other")]
        [field: SerializeField] public float WarmUp { get; private set; }

        public override string Key => "spawnHomingOrbs";

        public override void PopulateTokens(Dictionary<string, object> tokens)
        {
            base.PopulateTokens(tokens);
            tokens["distance"] = Distance;
            tokens["spinSpeed"] = SpinSpeed;
            tokens["amount"] = amount;
            tokens["maxRange"] = maxRange;
            tokens["pierce"] = pierce;
            tokens["damage"] = damage;
            tokens["fireCooldown"] = fireCooldown;
            tokens["armorPenetration"] = ArmorPenetration;
            tokens["ProcCoefficient"] = ProcCoefficient;
            tokens["knockback"] = Knockback;
            tokens["detectRadius"] = DetectRadius;
        }

        public override AbilityModule CreateModule()
        {
            return new SpawnHomingOrbs(this, amount.Create(), maxRange.Create(), pierce.Create(), damage.Create(), fireCooldown.Create());
        }
    }
}