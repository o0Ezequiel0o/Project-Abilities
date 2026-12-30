using System.Collections.Generic;
using UnityEngine;
using VContainer;
using Zeke.DamageSystem;
using Zeke.TeamSystem;

namespace Zeke.Items
{
    public class LapseAnchorItem : Item
    {
        public override ItemData Data => data;

        private readonly GameObject source;
        private readonly LapseAnchorItemData data;

        private TeamManager teamManager;
        private DamageableEventListener damageEventListener;

        private readonly List<Collider2D> hits = new List<Collider2D>();

        public LapseAnchorItem(GameObject source, LapseAnchorItemData data)
        {
            this.source = source;
            this.data = data;
        }

        [Inject]
        public void Construct(TeamManager teamManager)
        {
            this.teamManager = teamManager;
        }

        public override void Initialize()
        {
            base.Initialize();

            if (source.TryGetComponent(out damageEventListener))
            {
                damageEventListener.OnHit.Subscribe(OnHit, data.ProcPriority);
            }
        }

        public override void OnRemoved()
        {
            if (damageEventListener != null)
            {
                damageEventListener.OnHit.Unsubscribe(OnHit);
            }
        }

        private void OnHit(IHitDamageEvent damageEvent)
        {
            if (damageEvent.Receiver == null || damageEvent.Receiver.gameObject == source) return;

            Vector3 center = damageEvent.Receiver.transform.position;

            ContactFilter2D contactFilter = new ContactFilter2D() { layerMask = data.LayerMask, useLayerMask = true };
            int hitCount = Physics2D.OverlapCircle(center, data.Radius.GetValue(stacks), contactFilter, hits);

            for (int i = 0; i < hitCount; i++)
            {
                GameObject hit = hits[i].gameObject;

                if (teamManager.IsEnemy(source, hit))
                {
                    Pull(hit, center);
                }
            }
        }

        private void Pull(GameObject hit, Vector3 center)
        {
            Vector3 toCenter = center - hit.transform.position;
            float sqrDistance = toCenter.sqrMagnitude;

            float radius = data.Radius.GetValue(stacks);
            if (sqrDistance > radius * radius || radius <= 0f) return;

            float force = data.PullForce.GetValue(stacks);
            Vector3 pullForce = toCenter * (force / radius);

            if (hit.TryGetComponent(out Physics physics))
            {
                physics.AddForce(pullForce);
            }
        }
    }
}