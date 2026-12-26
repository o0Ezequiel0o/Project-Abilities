using System.Collections.Generic;
using UnityEngine;
using Zeke.DamageSystem;
using Zeke.TeamSystem;

namespace Zeke.Projectiles
{
    public class LightingBoltProjectile : DamageProjectileBase
    {
        [Header("Lighting Bolt | Spread")]
        [SerializeField] private float spreadMaxRadius = 3f;

        private float spreadTargets;

        private readonly List<Collider2D> hits = new List<Collider2D>();
        private readonly HashSet<GameObject> ignoreTargets = new HashSet<GameObject>();

        public void Launch(Vector3 position, float speed, Vector2 direction, float maxRange, DamageData damageData, float knockback, int pierce, float spreadTargets, GameObject source, Teams team)
        {
            this.spreadTargets = spreadTargets;
            LaunchDamage(position, speed, direction, maxRange, damageData, knockback, pierce, source, team);
        }
        
        protected override void OnPoolableRetrieved()
        {
            base.OnPoolableRetrieved();
            ignoreTargets.Clear();
        }

        protected override void OnHit(GameObject receiver)
        {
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