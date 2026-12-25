using System.Collections.Generic;
using UnityEngine;
using Zeke.DamageSystem;
using Zeke.StatusEffects;
using Zeke.TeamSystem;

namespace Zeke.Projectiles
{
    public class FireBallProjectile : DamageProjectileBase
    {
        [Header("Fireball Settings")]
        public StatusEffectData statusEffectToApply;

        private float damageRadius;
        private readonly List<Collider2D> hits = new List<Collider2D>();

        public void Launch(Vector3 position, float speed, Vector2 direction, float maxRange, DamageData damageData, float knockback, int pierce, float damageRadius, GameObject source, Teams team)
        {
            this.damageRadius = damageRadius;
            LaunchDamage(position, speed, direction, maxRange, damageData, knockback, pierce, source, team);
        }

        protected override void UpdatePiercing(RaycastHit2D hit)
        {
            currentHits += 1;

            if (pierce >= 0 && currentHits > pierce)
            {
                TeleportToHitPoint(hit.point);
                Explode();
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
                ApplyExplosionDamage(hits[i].gameObject);
            }

            Despawn();
        }

        private void ApplyExplosionDamage(GameObject receiver)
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