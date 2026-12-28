using UnityEngine;
using System;
using Zeke.Projectiles;
using Zeke.Stats;
using System.Collections.Generic;

namespace Zeke.Abilities.Modules
{
    [Serializable]
    public class ProjectileSpinnerData : GenericSpinnerData<SpinnerProjectile>
    {
        [SerializeField] private StatConfig damage;
        [SerializeField] private StatConfig pierce;

        [field: Space]

        [field: SerializeField] public float ArmorPenetration { get; private set; } = 0f;
        [field: SerializeField] public float ProcCoefficient { get; private set; } = 1f;
        [field: SerializeField] public float Knockback { get; private set; } = 0f;

        public override string Key => "projectileSpinner";

        public override void PopulateTokens(Dictionary<string, object> tokens)
        {
            base.PopulateTokens(tokens);
            tokens["damage"] = damage;
            tokens["pierce"] = pierce;
        }

        public override AbilityModule CreateModule()
        {
            return new ProjectileSpinner(this, distance.Create(), amount.Create(), speed.Create(), damage.Create(), pierce.Create());
        }
    }
}