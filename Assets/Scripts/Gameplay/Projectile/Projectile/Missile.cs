using UnityEngine;
using Zeke.DamageSystem;
using Zeke.TeamSystem;

namespace Zeke.Projectiles
{
    public class Missile : MissileBase
    {
        public void Launch(Vector3 position, float speed, Vector2 direction, float maxRange, DamageData damageData, float knockback, int pierce, Transform target, GameObject source, Teams team)
        {
            SetTarget(target);
            LaunchDamage(position, speed, direction, maxRange, damageData, knockback, pierce, source, team);
        }

        public void Launch(Vector3 position, float speed, Vector2 direction, float maxRange, DamageData damageData, float knockback, int pierce, GameObject source, Teams team)
        {
            LaunchDamage(position, speed, direction, maxRange, damageData, knockback, pierce, source, team);
        }
    }
}