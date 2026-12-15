using System;
using System.Collections.Generic;
using UnityEngine;
using Zeke.Projectiles;
using Zeke.Stats;

namespace Zeke.Abilities.Modules.Projectiles
{
    [Serializable]
    public class FireBasicProjectileData : FireDamageProjectileData<BasicProjectile>
    {
        [field: SerializeField] public Stat Pierce { get; private set; } = new Stat(0f, 0f, -1f, float.PositiveInfinity);

        public override string Key => "basicProjectile";

        public override void PopulateTokens(Dictionary<string, object> tokens)
        {
            base.PopulateTokens(tokens);
            tokens["pierce"] = Pierce;
        }

        public override FireProjectileType CreateProjectileTypeModule()
        {
            return new FireBasicProjectile(this, Damage.DeepCopy(), Pierce.DeepCopy());
        }
    }
}