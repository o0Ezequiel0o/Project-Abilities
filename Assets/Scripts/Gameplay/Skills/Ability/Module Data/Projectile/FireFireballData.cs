using UnityEngine;
using System;
using Zeke.Projectiles;
using Zeke.Stats;
using System.Collections.Generic;

namespace Zeke.Abilities.Modules.Projectiles
{
    [Serializable]
    public class FireFireballData : FireDamageProjectileData<FireBallProjectile>
    {
        [SerializeField] private Stat damageRadius;

        public override string Key => "fireball";

        public override void PopulateTokens(Dictionary<string, object> tokens)
        {
            base.PopulateTokens(tokens);
            tokens["damageRadius"] = damageRadius;
        }

        public override FireProjectileType CreateProjectileTypeModule()
        {
            return new FireFireball(this, Damage.DeepCopy(), Pierce.DeepCopy(), damageRadius.DeepCopy());
        }
    }
}