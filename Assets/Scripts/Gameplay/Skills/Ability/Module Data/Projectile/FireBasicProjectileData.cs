using System;
using Zeke.Projectiles;

namespace Zeke.Abilities.Modules.Projectiles
{
    [Serializable]
    public class FireBasicProjectileData : FireDamageProjectileData<BasicProjectile>
    {
        public override string Key => "basicProjectile";

        public override FireProjectileType CreateProjectileTypeModule()
        {
            return new FireBasicProjectile(this, Damage.DeepCopy());
        }
    }
}