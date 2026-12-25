using UnityEngine;
using System;
using Zeke.Projectiles;
using Zeke.Stats;
using System.Collections.Generic;

namespace Zeke.Abilities.Modules.Projectiles
{
    [Serializable]
    public class FireBoomerangData : FireDamageProjectileData<BoomerangProjectile>
    {
        [SerializeField] private Stat maxBoomerangs;

        public override string Key => "boomerang";

        public override void PopulateTokens(Dictionary<string, object> tokens)
        {
            base.PopulateTokens(tokens);
            tokens["maxBoomerangs"] = maxBoomerangs;
        }

        public override FireProjectileType CreateProjectileTypeModule()
        {
            return new FireBoomerang(this, Damage.DeepCopy(), Pierce.DeepCopy(), maxBoomerangs.DeepCopy());
        }
    }
}