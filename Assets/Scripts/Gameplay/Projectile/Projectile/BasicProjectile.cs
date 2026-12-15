using UnityEngine;
using VContainer;
using Zeke.TeamSystem;

namespace Zeke.Projectiles
{
    public class BasicProjectile : DamageProjectileBase
    {
        [SerializeField] protected bool allyCollision;
        [SerializeField] protected bool allyDamage;

        protected TeamManager teamManager;

        [Inject]
        public void Construct(TeamManager teamManager)
        {
            this.teamManager = teamManager;
        }

        protected override bool OnCollision(RaycastHit2D hit)
        {
            GameObject receiver = hit.collider.gameObject;

            if (receiver == SourceUser) return false;

            bool IsAlly() => teamManager.IsAlly(Team, receiver);

            if (teamManager.IsEnemy(Team, receiver) || (IsAlly() && allyDamage))
            {
                Hit(receiver);
                TeleportToHitPoint(hit.point);
            }
            else if (!allyCollision && IsAlly())
            {
                return false;
            }

            Despawn();
            return true;
        }

        protected virtual void Hit(GameObject receiver)
        {
            bool damageRejected = DealDamage(receiver);

            if (!damageRejected)
            {
                ApplyKnockback(receiver, Direction);
            }
        }
    }
}