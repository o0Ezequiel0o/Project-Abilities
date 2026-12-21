using System.Collections.Generic;
using UnityEngine;
using VContainer;

namespace Zeke.Entities
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Physics), typeof(EntityMove))]
    public class EntitySeparation : MonoBehaviour
    {
        [SerializeField] private EntityPhysics physics;
        [SerializeField] private EntityMove entityMove;

        [Space]

        [Min(0f), SerializeField] private float separationDistance = 0.6f;
        [Min(0f), SerializeField] private float separationForce = 1f;

        [Space]

        [SerializeField] private LayerMask objectLayer;

        private readonly List<Collider2D> hits = new List<Collider2D>(16);
        private ContactFilter2D obstacleFilter;

        private EntitySeparationController controller;
        private Transform cachedTransform;
        private int bucketIndex = -1;
        private bool isRegistered;

        public float SeparationDistance => separationDistance;
        public Transform CachedTransform => cachedTransform;
        public bool ShouldSeparate => physics.MoveForces != Vector2.zero && entityMove.MoveDirection != Vector2.zero;

        [Inject]
        public void Construct(EntitySeparationController controller)
        {
            this.controller = controller;
        }

        public void ApplySeparation(Vector2 separationVector, float maxWeight)
        {
            if (!ShouldSeparate) return;

            Vector2 position = cachedTransform.position;
            bool hitObstacle = false;

            int count = Physics2D.OverlapCircle(position, separationDistance, obstacleFilter, hits);

            for (int i = 0; i < count; i++)
            {
                Vector2 closestPoint = hits[i].ClosestPoint(position);
                Vector2 difference = position - closestPoint;
                float distance = difference.magnitude;

                if (distance > 0.0001f && distance < separationDistance)
                {
                    float weight = 1f - (distance / separationDistance);

                    if (weight > maxWeight) maxWeight = weight;
                    separationVector += (difference / distance) * weight;
                    hitObstacle = true;
                }
            }

            if (maxWeight <= 0f) return;

            float pushStrength = Mathf.Min(maxWeight, 1f);

            Vector2 pushDir = separationVector.sqrMagnitude > 0.0001f
                ? separationVector.normalized
                : new Vector2(-entityMove.MoveDirection.y, entityMove.MoveDirection.x).normalized;

            if (hitObstacle)
            {
                Vector2 moveDir = entityMove.MoveDirection.normalized;
                float alignment = Vector2.Dot(pushDir, moveDir);

                if (alignment < 0f)
                {
                    Vector2 tangent = new Vector2(-pushDir.y, pushDir.x);

                    if (Vector2.Dot(tangent, physics.MoveForces) < 0f)
                    {
                        tangent = -tangent;
                    }

                    pushDir = (pushDir + tangent * (-alignment * 0.75f)).normalized;
                }
            }

            physics.AddForce(pushDir * (separationForce * pushStrength));
        }

        private void Awake()
        {
            cachedTransform = transform;
            obstacleFilter = new ContactFilter2D
            {
                layerMask = objectLayer,
                useLayerMask = true
            };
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
            if (!isRegistered || controller == null) return;

            controller.Unregister(this, bucketIndex);
            isRegistered = false;
            bucketIndex = -1;
        }

        private void TryRegister()
        {
            if (isRegistered || controller == null) return;

            bucketIndex = controller.Register(this);
            isRegistered = true;
        }
    }
}