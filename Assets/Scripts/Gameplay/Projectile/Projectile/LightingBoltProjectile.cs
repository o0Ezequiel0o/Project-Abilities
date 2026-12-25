using System.Collections.Generic;
using UnityEngine;
using VContainer;
using Zeke.DamageSystem;
using Zeke.TeamSystem;

namespace Zeke.Projectiles
{
    public class LightingBoltProjectile : DamageProjectileBase
    {
        [SerializeField] private bool allyCollision;

        [Header("Lighting Bolt | Spread")]
        [SerializeField] private float spreadMaxRadius = 3f;

        private float spreadTargets;

        private readonly List<Collider2D> hits = new List<Collider2D>();
        private readonly HashSet<GameObject> ignoreTargets = new HashSet<GameObject>();

        private TeamManager teamManager;

        [Inject]
        public void Construct(TeamManager teamManager)
        {
            this.teamManager = teamManager;
        }

        public override void OnRetrievedFromPool()
        {
            base.OnRetrievedFromPool();
            ignoreTargets.Clear();
        }

        public void Launch(Vector3 position, float speed, Vector2 direction, float maxRange, DamageData damageData, float knockback, float spreadTargets, GameObject source, Teams team)
        {
            this.spreadTargets = spreadTargets;
            LaunchDamage(position, speed, direction, maxRange, damageData, knockback, source, team);
        }

        protected override bool OnCollision(RaycastHit2D hit)
        {
            GameObject receiver = hit.collider.gameObject;

            if (receiver == SourceUser) return false;

            bool IsAlly() => teamManager.IsAlly(Team, receiver);

            if (teamManager.IsEnemy(Team, receiver))
            {
                Hit(hit.transform.gameObject);
            }
            else if (!allyCollision && IsAlly())
            {
                return false;
            }

            TeleportToHitPoint(hit.point);
            Despawn();
            return true;
        }

        private void Hit(GameObject receiver)
        {
            bool damageRejected = DealDamage(receiver);

            if (damageRejected) return;

            ApplyKnockback(receiver, Direction);

            if (spreadTargets > 0)
            {
                spreadTargets -= 1;
                ignoreTargets.Add(receiver);
                SpreadToNearTargets(receiver);
            }
        }

        private void SpreadToNearTargets(GameObject receiver)
        {
            hits.Clear();

            ContactFilter2D contactFilter = new ContactFilter2D() { layerMask = hitLayer, useLayerMask = true };
            Physics2D.OverlapCircle(receiver.transform.position, spreadMaxRadius, contactFilter, hits);

            for (int i = 0; i < hits.Count; i++)
            {
                if (teamManager.IsAlly(Team, hits[i].gameObject)) continue;
                if (ignoreTargets.Contains(hits[i].gameObject)) continue;

                Hit(hits[i].gameObject);
                break;
            }
        }
    }
}