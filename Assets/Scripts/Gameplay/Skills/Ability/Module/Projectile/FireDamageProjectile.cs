using UnityEngine;
using Zeke.PoolableGameObjects;
using Zeke.TeamSystem;
using Zeke.DamageSystem;
using Zeke.Projectiles;
using Zeke.Stats;

namespace Zeke.Abilities.Modules.Projectiles
{
    public abstract class FireDamageProjectile<T> : FireProjectileType where T : DamageProjectileBase
    {
        private readonly FireDamageProjectileData<T> data;
        private readonly Stat damage;

        protected readonly GameObjectPool<T> projectilePool = new GameObjectPool<T>();

        public FireDamageProjectile(FireDamageProjectileData<T> data, Stat damage)
        {
            this.data = data;
            this.damage = damage;
        }

        public override void LaunchProjectile(Vector3 position, Vector3 direction, float speed, float maxRange, GameObject source)
        {
            DamageData damageData = new DamageData(damage.Value, data.ArmorPenetration, data.ProcCoefficient);
            LaunchProjectile(position, direction, damageData, data.Knockback, speed, maxRange, source, TeamManager.Instance.GetTeam(source));
        }

        public abstract void LaunchProjectile(Vector3 position, Vector3 direction, DamageData damageData, float knockback, float speed, float maxRange, GameObject source, Teams team);

        public override void Upgrade(int levels)
        {
            damage.Upgrade(levels);
        }

        public override void Destroy()
        {
            projectilePool.Clear();
        }
    }
}