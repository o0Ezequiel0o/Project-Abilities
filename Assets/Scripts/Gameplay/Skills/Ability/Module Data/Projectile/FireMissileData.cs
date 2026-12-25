using System;
using System.Collections.Generic;
using Zeke.Projectiles;

namespace Zeke.Abilities.Modules.Projectiles
{
    [Serializable]
    public class FireMissileData : FireDamageProjectileData<Missile>
    {
        public override string Key => "basicProjectile";

        public override void PopulateTokens(Dictionary<string, object> tokens)
        {
            base.PopulateTokens(tokens);
            tokens["pierce"] = Pierce;
        }

        public override FireProjectileType CreateProjectileTypeModule()
        {
            return new FireMissile(this, Damage.DeepCopy(), Pierce.DeepCopy());
        }
    }
}