using UnityEngine;
using Zeke.DamageSystem;
using Zeke.TeamSystem;

namespace Zeke.Projectiles
{
    public class SpinnerProjectile : DamageProjectileBase
    {
        public void Launch(Vector3 position, float speed, Vector2 direction, float maxRange, DamageData damageData, float knockback, int pierce, GameObject source, Teams team)
        {
            LaunchDamage(position, speed, direction, maxRange, damageData, knockback, pierce, source, team);
        }

        protected override void Hit(GameObject receiver)
        {
            bool damageRejected = DealDamage(receiver);

            if (!damageRejected && SourceUser != null)
            {
                Vector2 direction = (receiver.transform.position - SourceUser.transform.position).normalized;
                ApplyKnockback(receiver, direction);
            }

            OnHit(receiver);
        }
    }
}