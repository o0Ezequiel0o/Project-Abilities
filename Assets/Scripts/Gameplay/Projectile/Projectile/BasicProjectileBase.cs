using UnityEngine;
using VContainer;
using Zeke.DamageSystem;
using Zeke.TeamSystem;

namespace Zeke.Projectiles
{
    public class BasicProjectileBase : DamageProjectileBase
    {
        [SerializeField] protected bool allyCollision = false;
        [SerializeField] private bool allyDamage = false;

        protected bool AllyDamage => allyDamage && allyCollision;

        protected TeamManager teamManager;

        private int pierce = 0;
        private int currentHits = 0;

        [Inject]
        public void Construct(TeamManager teamManager)
        {
            this.teamManager = teamManager;
        }

        public override void OnRetrievedFromPool()
        {
            base.OnRetrievedFromPool();
            currentHits = 0;
            pierce = 0;
        }

        public void LaunchBasic(Vector3 position, float speed, Vector2 direction, float maxRange, DamageData damageData, float knockback, int pierce, GameObject source, Teams team)
        {
            this.pierce = pierce;
            LaunchDamage(position, speed, direction, maxRange, damageData, knockback, source, team);
            OnLaunch(position, speed, direction, maxRange, damageData, knockback, pierce, source, team);
        }

        protected override void OnLaunch(Vector3 position, float speed, Vector2 direction, float maxRange, DamageData damageData, float knockback, GameObject source, Teams team) { }

        protected virtual void OnLaunch(Vector3 position, float speed, Vector2 direction, float maxRange, DamageData damageData, float knockback, int pierce, GameObject source, Teams team) { }

        protected override bool OnCollision(RaycastHit2D hit)
        {
            GameObject receiver = hit.collider.gameObject;

            if (receiver == SourceUser) return false;
            if (objectsNotExited.Contains(hit.collider.gameObject)) return false;

            bool IsAlly() => teamManager.IsAlly(Team, receiver);

            if (teamManager.IsEnemy(Team, receiver) || (IsAlly() && AllyDamage))
            {
                Hit(receiver);
            }
            else if (!allyCollision && IsAlly())
            {
                return false;
            }

            UpdatePiercing(hit);
            return true;
        }

        protected virtual void OnHit(GameObject receiver) { }

        protected virtual void UpdatePiercing(RaycastHit2D hit)
        {
            currentHits += 1;

            if (pierce >= 0 && currentHits > pierce)
            {
                TeleportToHitPoint(hit.point);
                Despawn();
            }
        }

        protected virtual void Hit(GameObject receiver)
        {
            bool damageRejected = DealDamage(receiver);

            if (!damageRejected)
            {
                ApplyKnockback(receiver, Direction);
            }

            OnHit(receiver);
        }
    }
}