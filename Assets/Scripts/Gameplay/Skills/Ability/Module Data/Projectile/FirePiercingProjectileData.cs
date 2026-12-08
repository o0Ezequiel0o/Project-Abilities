using UnityEngine;
using System;
using Zeke.Projectiles;
using Zeke.Stats;
using System.Collections.Generic;

namespace Zeke.Abilities.Modules.Projectiles
{
    [Serializable]
    public class FirePiercingProjectileData : FireDamageProjectileData<PiercingProjectile>
    {
        [SerializeField] private Stat pierce;

        public override string Key => "piercingProjectile";

        public override void PopulateTokens(Dictionary<string, object> tokens)
        {
            base.PopulateTokens(tokens);
            tokens["pierce"] = pierce;
        }

        public override FireProjectileType CreateProjectileTypeModule()
        {
            return new FirePiercingProjectile(this, Damage.DeepCopy(), pierce.DeepCopy());
        }
    }
}