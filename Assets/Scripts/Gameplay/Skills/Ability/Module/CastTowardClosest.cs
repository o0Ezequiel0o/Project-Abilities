using System.Collections.Generic;
using UnityEngine;
using Zeke.TeamSystem;
using Zeke.Stats;
using VContainer;

namespace Zeke.Abilities.Modules
{
    public class CastTowardClosest : AbilityModule
    {
        private readonly CastTowardClosestData data;

        private readonly AbilityModule module;
        private readonly Stat targetRadius;

        private Transform pivot;
        private Transform newSpawn;

        private GameObject source;

        private readonly List<RaycastHit2D> hits = new List<RaycastHit2D>(8);

        private TeamManager teamManager;

        public CastTowardClosest(CastTowardClosestData data, AbilityModule module, Stat targetRadius)
        {
            this.data = data;
            this.module = module;
            this.targetRadius = targetRadius;
        }

        [Inject]
        public void Construct(TeamManager teamManager)
        {
            this.teamManager = teamManager;
        }

        public override void Inject(IObjectResolver resolver)
        {
            base.Inject(resolver);
            module.Inject(resolver);
        }

        public override void OnInitialization(AbilityController controller, Transform spawn, GameObject source, Ability ability)
        {
            this.source = source;

            pivot = new GameObject("CastTowardsClosest_Pivot").transform;
            newSpawn = new GameObject("CastPoition").transform;

            pivot.parent = source.transform;
            newSpawn.parent = pivot;

            pivot.localPosition = Vector3.zero;
            newSpawn.localPosition = data.Offset;

            module.OnInitialization(controller, newSpawn, source, ability);
        }

        public override bool CanActivate() => module.CanActivate();
        public override bool CanUpgrade() => module.CanUpgrade();

        public override void Activate(bool holding)
        {
            module.Activate(holding);
        }

        public override void Deactivate()
        {
            module.Deactivate();
        }

        public override void Update()
        {
            FaceTowardsTarget(pivot);
            module.Update();
        }

        public override void UpdateActive()
        {
            module.UpdateActive();
        }

        public override void UpdateInactive()
        {
            module.UpdateInactive();
        }

        public override void LateUpdate()
        {
            module.LateUpdate();
        }

        public override void Upgrade(int levels)
        {
            targetRadius.Upgrade(levels);
            module.Upgrade(levels);
        }

        public override void Destroy()
        {
            module.Destroy();

            if (pivot != null)
            {
                Object.Destroy(pivot.gameObject);
            }
            if (newSpawn != null)
            {
                Object.Destroy(newSpawn.gameObject);
            }
        }

        private void FaceTowardsTarget(Transform transform)
        {
            ContactFilter2D contactFilter = new ContactFilter2D() { layerMask = data.TargetLayer, useLayerMask = true };
            int hitsAmount = Physics2D.CircleCast(transform.position, targetRadius.Value, Vector2.zero, contactFilter, hits, 0f);

            for (int i = 0; i < hitsAmount; i++)
            {
                GameObject receiver = hits[i].collider.gameObject;

                if (source == receiver) continue;
                if (teamManager.IsAlly(source, receiver)) continue;

                Vector2 direction = (receiver.transform.position - source.transform.position).normalized;
                transform.rotation = Quaternion.Euler(0f, 0f, GetRotation(direction));
            }
        }

        protected float GetRotation(Vector2 direction)
        {
            return Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;
        }
    }
}