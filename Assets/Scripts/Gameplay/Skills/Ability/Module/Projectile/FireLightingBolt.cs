using UnityEngine;
using Zeke.TeamSystem;
using Zeke.DamageSystem;
using Zeke.Projectiles;
using Zeke.Stats;

namespace Zeke.Abilities.Modules.Projectiles
{
    public class FireLightingBolt : FireDamageProjectile<LightingBoltProjectile>
    {
        private readonly FireLightingBoltData data;

        private readonly Stat spreadTargets;

        public FireLightingBolt(FireLightingBoltData data, Stat damage, Stat pierce, Stat spreadTargets) : base(data, damage, pierce)
        {
            this.data = data;
            this.spreadTargets = spreadTargets;
        }

        public override bool CanLaunchProjectile() => true;

        public override void LaunchProjectile(Vector3 position, Vector3 direction, DamageData damageData, float knockback, float speed, float maxRange, int pierce, GameObject source, Teams team)
        {
            LightingBoltProjectile projectile = projectilePool.Get(data.Prefab);
            projectile.Launch(position, speed, direction, maxRange, damageData, knockback, pierce, spreadTargets.Value, source, team);
            projectile.gameObject.SetActive(true);
        }

        public override void Upgrade(int levels)
        {
            base.Upgrade(levels);
            spreadTargets.Upgrade(levels);
        }
    }
}