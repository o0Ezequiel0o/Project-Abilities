using System.Collections.Generic;
using UnityEngine;
using VContainer;

namespace Zeke.Entities
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Physics))]
    [RequireComponent(typeof(EntityMove))]
    public class EntitySeparation : MonoBehaviour
    {
        [SerializeField] private EntityPhysics physics;
        [SerializeField] private EntityMove entityMove;

        [Space]

        [Min(0f), SerializeField] private float separationDistance = 0.6f;
        [Min(0f), SerializeField] private float separationForce = 1f;

        [Space]

        [SerializeField] private LayerMask entityLayer;
        [SerializeField] private LayerMask objectLayer;

        private LayerMask Layers => entityLayer | objectLayer;

        private readonly List<Collider2D> hits = new List<Collider2D>(4);

        private int bucketIndex = 0;

        private EntitySeparationController controller;
        private Transform cachedTransform;

        [Inject]
        public void Construct(EntitySeparationController controller)
        {
            this.controller = controller;
        }

        public void UpdateSeparation()
        {
            if (physics.MoveForces == Vector2.zero) return;
            if (entityMove.MoveDirection == Vector2.zero) return;

            Vector3 position = cachedTransform.position;

            ContactFilter2D contactFilter = new ContactFilter2D() { layerMask = Layers, useLayerMask = true };
            int count = Physics2D.OverlapCircle(position, separationDistance, contactFilter, hits);

            Vector3 averageDirection = Vector3.zero;

            for (int i = 0; i < count; i++)
            {
                Vector3 neighborPosition;

                if (controller.CachedTransforms.TryGetValue(hits[i], out Transform neighbourTransform))
                {
                    neighborPosition = neighbourTransform.position;
                }
                else
                {
                    neighborPosition = hits[i].ClosestPoint(position);
                }

                averageDirection += (position - neighborPosition).normalized;
            }

            if (averageDirection != Vector3.zero)
            {
                averageDirection = (averageDirection + (Vector3)physics.MoveForces.normalized).normalized;
                physics.AddForce(separationForce * controller.ForceMultiplier, averageDirection);
            }
        }

        private void Awake()
        {
            cachedTransform = transform;
        }

        private void Start()
        {
            TryRegister();
        }

        private void OnEnable()
        {
            if (didStart)
            {
                TryRegister();
            }
        }

        private void OnDisable()
        {
            if (controller == null) return;
            controller.Unregister(this, bucketIndex);
        }

        private void TryRegister()
        {
            bucketIndex = controller.Register(this);
        }
    }
}