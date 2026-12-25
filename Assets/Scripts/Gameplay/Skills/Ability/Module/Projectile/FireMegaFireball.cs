using UnityEngine;
using Zeke.TeamSystem;
using Zeke.DamageSystem;
using Zeke.Projectiles;
using Zeke.Stats;

namespace Zeke.Abilities.Modules.Projectiles
{
    public class FireMegaFireball : FireDamageProjectile<MegaFireballProjectile>
    {
        private readonly FireMegaFireballData data;

        private readonly Stat fireballsAmount;

        public FireMegaFireball(FireMegaFireballData data, Stat damage, Stat pierce, Stat fireballsAmount) : base(data, damage, pierce)
        {
            this.data = data;
            this.fireballsAmount = fireballsAmount;
        }

        public override bool CanLaunchProjectile() => true;

        public override void LaunchProjectile(Vector3 position, Vector3 direction, DamageData damageData, float knockback, float speed, float maxRange, int pierce, GameObject source, Teams team)
        {
            MegaFireballProjectile projectile = projectilePool.Get(data.Prefab);
            projectile.Launch(position, speed, direction, maxRange, damageData, knockback, pierce, data.ExplosionRadius, fireballsAmount.ValueInt, source, team);
            projectile.gameObject.SetActive(true);
        }

        public override void Upgrade(int levels)
        {
            base.Upgrade(levels);
            fireballsAmount.Upgrade(levels);
        }
    }
}