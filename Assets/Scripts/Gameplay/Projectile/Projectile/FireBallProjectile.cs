using System.Collections.Generic;
using UnityEngine;
using VContainer;
using Zeke.DamageSystem;
using Zeke.StatusEffects;
using Zeke.TeamSystem;

namespace Zeke.Projectiles
{
    public class FireBallProjectile : DamageProjectileBase
    {
        [SerializeField] protected bool allyCollision;

        [Header("Fireball Settings")]
        public StatusEffectData statusEffectToApply;

        private float damageRadius;
        private readonly List<Collider2D> hits = new List<Collider2D>();

        private TeamManager teamManager;

        [Inject]
        public void Construct(TeamManager teamManager)
        {
            this.teamManager = teamManager;
        }

        public void Launch(Vector3 position, float speed, Vector2 direction, float maxRange, DamageData damageData, float knockback, float damageRadius, GameObject source, Teams team)
        {
            this.damageRadius = damageRadius;
            LaunchDamage(position, speed, direction, maxRange, damageData, knockback, source, team);
        }

        protected override bool OnCollision(RaycastHit2D hit)
        {
            GameObject receiver = hit.collider.gameObject;

            if (receiver == SourceUser) return false;

            bool IsAlly() => teamManager.IsAlly(Team, receiver);

            if (teamManager.IsEnemy(Team, receiver) || (allyCollision && IsAlly()))
            {                
                TeleportToHitPoint(hit.point);
                StopLoopingHits();
                Explode();
                return true;
            }
            else
            {
                return false;
            }
                
        }

        protected override void OnMaxDistanceReached()
        {
            Explode();
        }

        private void Explode()
        {
            hits.Clear();

            ContactFilter2D contactFilter = new ContactFilter2D() { layerMask = hitLayer, useLayerMask = true };
            Physics2D.OverlapCircle(TipPosition, damageRadius, contactFilter, hits);

            for (int i = 0; i < hits.Count; i++)
            {
                Hit(hits[i].gameObject);
            }

            Despawn();
        }

        void Hit(GameObject receiver)
        {
            if (teamManager.IsAlly(Team, receiver)) return;

            if (Physics2D.Linecast(TipPosition, receiver.transform.position, blockLayer)) return;

            bool damageRejected = DealDamage(receiver);

            if (damageRejected) return;

            if (receiver.TryGetComponent(out StatusEffectHandler statusEffectHandler))
            {
                statusEffectHandler.ApplyEffect(statusEffectToApply, SourceUser);
            }

            ApplyKnockback(receiver, Direction);
        }
    }
}