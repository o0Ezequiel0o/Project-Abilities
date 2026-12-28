using UnityEngine;
using System;
using Zeke.Stats;
using System.Collections.Generic;

namespace Zeke.Abilities.Modules.Projectiles
{
    [Serializable]
    public class FireProjectileData : AbilityModuleData
    {
        [field: Header("Casting")]
        [field: SerializeField] public float FireDistance { get; private set; }
        [field: SerializeField] public Limits Spread { get; private set; } = Limits.Zero;

        [field: Space]

        [SerializeField] private StatConfig speed;
        [SerializeField] private StatConfig maxRange;

        [SerializeReferenceDropdown, SerializeReference] private FireProjectileTypeData projectile;

        public override string Key => "FireProjectile";

        public override void PopulateTokens(Dictionary<string, object> tokens)
        {
            base.PopulateTokens(tokens);
            tokens["speed"] = speed;
            tokens["maxRange"] = maxRange;

            if (projectile == null) return;

            Dictionary<string, object> childTokens = new Dictionary<string, object>();
            projectile.PopulateTokens(childTokens);
            tokens[projectile.Key] = childTokens;

        }

        public override AbilityModule CreateModule()
        {
            return new FireProjectile(this, projectile.CreateProjectileTypeModule(), speed.Create(), maxRange.Create());
        }
    }
}