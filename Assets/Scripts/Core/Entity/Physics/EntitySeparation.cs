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

        public void UpdateSeparation(float multiplier)
        {
            if (physics.MoveForces == Vector2.zero) return;
            if (entityMove.MoveDirection == Vector2.zero) return;

            Vector2 position = cachedTransform.position;

            ContactFilter2D contactFilter = new ContactFilter2D() { layerMask = Layers, useLayerMask = true };
            int count = Physics2D.OverlapCircle(position, separationDistance, contactFilter, hits);

            Vector2 separationVector = Vector2.zero;
            float maxWeight = 0f;
            bool hitObstacle = false;

            for (int i = 0; count > i; i++)
            {
                Vector2 neighborPosition;

                bool isEntity = controller.CachedTransforms.TryGetValue(hits[i], out Transform neighbourTransform);

                if (isEntity)
                {
                    neighborPosition = neighbourTransform.position;
                }
                else
                {
                    neighborPosition = hits[i].ClosestPoint(position);
                    hitObstacle = true;
                }

                Vector2 difference = position - neighborPosition;
                float distance = difference.magnitude;

                if (distance > 0.0001f && separationDistance > distance)
                {
                    float weight = 1f - (distance / separationDistance);

                    if (weight > maxWeight) maxWeight = weight;
                    separationVector += (difference / distance) * weight;
                }
            }

            if (maxWeight > 0f)
            {
                float pushStrength = Mathf.Min(maxWeight, 1f);

                Vector2 pushDir = separationVector.sqrMagnitude > 0.0001f
                    ? separationVector.normalized
                    : new Vector2(-entityMove.MoveDirection.y, entityMove.MoveDirection.x).normalized;

                if (hitObstacle)
                {
                    Vector2 moveDir = entityMove.MoveDirection.normalized;
                    float alignment = Vector2.Dot(pushDir, moveDir);

                    if (0f > alignment)
                    {
                        Vector2 tangent = new Vector2(-pushDir.y, pushDir.x);

                        if (0f > Vector2.Dot(tangent, physics.MoveForces))
                        {
                            tangent = -tangent;
                        }

                        pushDir = (pushDir + tangent * (-alignment * 0.75f)).normalized;
                    }
                }

                physics.AddForce(pushDir * (separationForce * pushStrength));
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