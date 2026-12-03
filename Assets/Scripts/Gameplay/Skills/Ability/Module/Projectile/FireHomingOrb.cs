using UnityEngine;
using VContainer;
using Zeke.DamageSystem;
using Zeke.Projectiles;
using Zeke.Stats;
using Zeke.TeamSystem;

namespace Zeke.Abilities.Modules.Projectiles
{
    public class FireHomingOrb : FireDamageProjectile<HomingOrbProjectile>
    {
        private readonly FireHomingOrbData data;

        private readonly Stat pierce;
        
        private TeamManager teamManager;

        public FireHomingOrb(FireHomingOrbData data, Stat damage, Stat pierce) : base(data, damage)
        {
            this.data = data;
            this.pierce = pierce;
        }

        [Inject]
        public void Construct(TeamManager teamManager)
        {
            this.teamManager = teamManager;
        }

        public override bool CanLaunchProjectile() => true;

        public override void LaunchProjectile(Vector3 position, Vector3 direction, DamageData damageData, float knockback, float speed, float maxRange, GameObject source, Teams team)
        {
            Transform target = TargetAwareness.GetClosestTargetToDirection(position, direction, data.TargetRange, data.TargetLayer, data.BlockLayer, target => teamManager.IsEnemy(source, target));
            HomingOrbProjectile projectile = projectilePool.Get(data.Prefab);
            projectile.Launch(position, speed, direction, maxRange, damageData, knockback, pierce.ValueInt, target, source, team);
            projectile.gameObject.SetActive(true);
        }

        public override void Upgrade(int levels)
        {
            base.Upgrade(levels);
            pierce.Upgrade(levels);
        }
    }
}