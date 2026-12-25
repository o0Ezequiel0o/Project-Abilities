using UnityEngine;
using Zeke.TeamSystem;
using Zeke.DamageSystem;
using Zeke.Projectiles;
using Zeke.Stats;

namespace Zeke.Abilities.Modules.Projectiles
{
    public class FireBoomerang : FireDamageProjectile<BoomerangProjectile>
    {
        private readonly FireBoomerangData data;

        private readonly Stat maxBoomerangs;

        private int currentProjectiles = 0;

        public FireBoomerang(FireBoomerangData data, Stat damage, Stat pierce, Stat maxBoomerangs) : base(data, damage, pierce)
        {
            this.data = data;
            this.maxBoomerangs = maxBoomerangs;
        }

        public override bool CanLaunchProjectile() => currentProjectiles < maxBoomerangs.Value;

        public override void LaunchProjectile(Vector3 position, Vector3 direction, DamageData damageData, float knockback, float speed, float maxRange, int pierce, GameObject source, Teams team)
        {
            BoomerangProjectile projectile = projectilePool.Get(data.Prefab);
            projectile.Launch(position, speed, direction, maxRange, damageData, knockback, pierce, source, team);
            projectile.gameObject.SetActive(true);

            projectile.OnDespawn.AddListener(OnProjectileDespawn);
            currentProjectiles += 1;
        }

        public override void Upgrade(int levels)
        {
            base.Upgrade(levels);
            maxBoomerangs.Upgrade(levels);
        }

        private void OnProjectileDespawn(Projectile projectile)
        {
            projectile.OnDespawn.RemoveListener(OnProjectileDespawn);
            currentProjectiles -= 1;
        }
    }
}