using UnityEngine;
using Zeke.TeamSystem;
using Zeke.DamageSystem;
using Zeke.Projectiles;
using Zeke.Stats;

namespace Zeke.Abilities.Modules.Projectiles
{
    public class FireFireball : FireDamageProjectile<FireBallProjectile>
    {
        private readonly FireFireballData data;

        private readonly Stat damageRadius;

        public FireFireball(FireFireballData data, Stat damage, Stat pierce, Stat damageRadius) : base(data, damage, pierce)
        {
            this.data = data;
            this.damageRadius = damageRadius;
        }

        public override bool CanLaunchProjectile() => true;

        public override void LaunchProjectile(Vector3 position, Vector3 direction, DamageData damageData, float knockback, float speed, float maxRange, int pierce, GameObject source, Teams team)
        {
            FireBallProjectile projectile = projectilePool.Get(data.Prefab);
            projectile.Launch(position, speed, direction, maxRange, damageData, knockback, pierce, damageRadius.Value, source, team);
            projectile.gameObject.SetActive(true);
        }

        public override void Upgrade(int levels)
        {
            base.Upgrade(levels);
            damageRadius.Upgrade(levels);
        }
    }
}