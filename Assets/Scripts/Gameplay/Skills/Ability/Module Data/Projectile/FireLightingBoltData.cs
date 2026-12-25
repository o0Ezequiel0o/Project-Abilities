using UnityEngine;
using System;
using Zeke.Projectiles;
using Zeke.Stats;
using System.Collections.Generic;

namespace Zeke.Abilities.Modules.Projectiles
{
    [Serializable]
    public class FireLightingBoltData : FireDamageProjectileData<LightingBoltProjectile>
    {
        [SerializeField] private Stat spreadTargets;

        public override string Key => "lightingBolt";

        public override void PopulateTokens(Dictionary<string, object> tokens)
        {
            base.PopulateTokens(tokens);
            tokens["spreadTargets"] = spreadTargets;
        }

        public override FireProjectileType CreateProjectileTypeModule()
        {
            return new FireLightingBolt(this, Damage.DeepCopy(), Pierce.DeepCopy(), spreadTargets.DeepCopy());
        }
    }
}