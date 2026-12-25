using UnityEngine;
using VContainer;
using Zeke.DamageSystem;
using Zeke.Projectiles;
using Zeke.Stats;
using Zeke.TeamSystem;

namespace Zeke.Abilities.Modules.Projectiles
{
    public abstract class FireDamageProjectile<T> : FireProjectileType where T : DamageProjectileBase
    {
        private readonly FireDamageProjectileData<T> data;

        private readonly Stat damage;
        private readonly Stat pierce;

        protected ProjectilePool projectilePool;
        
        private TeamManager teamManager;

        public FireDamageProjectile(FireDamageProjectileData<T> data, Stat damage, Stat pierce)
        {
            this.data = data;
            this.damage = damage;
            this.pierce = pierce;
        }

        [Inject]
        public void Construct(ProjectilePool projectilePool, TeamManager teamManager)
        {
            this.teamManager = teamManager;
            this.projectilePool = projectilePool;
        }

        public override void LaunchProjectile(Vector3 position, Vector3 direction, float speed, float maxRange, GameObject source)
        {
            DamageData damageData = new DamageData(damage.Value, data.ArmorPenetration, data.ProcCoefficient);
            LaunchProjectile(position, direction, damageData, data.Knockback, speed, maxRange, pierce.ValueInt, source, teamManager.GetTeam(source));
        }

        public abstract void LaunchProjectile(Vector3 position, Vector3 direction, DamageData damageData, float knockback, float speed, float maxRange, int pierce, GameObject source, Teams team);

        public override void Upgrade(int levels)
        {
            damage.Upgrade(levels);
        }

        public override void Destroy() { }
    }
}