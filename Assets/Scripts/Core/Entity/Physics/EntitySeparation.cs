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

        [Inject]
        public void Construct(EntitySeparationController controller)
        {
            this.controller = controller;
            TryRegister();
        }

        public void UpdateSeparation()
        {
            if (physics.MoveForces == Vector2.zero) return;
            if (entityMove.MoveDirection == Vector2.zero) return;

            hits.Clear();

            ContactFilter2D contactFilter = new ContactFilter2D() { layerMask = Layers, useLayerMask = true };
            Physics2D.OverlapCircle(transform.position, separationDistance, contactFilter, hits);

            Vector3 averageDirection = Vector3.zero;

            for (int i = 0; i < hits.Count; i++)
            {
                averageDirection += (transform.position - hits[i].transform.position).normalized;
            }

            if (averageDirection != Vector3.zero)
            {
                averageDirection = (averageDirection + (Vector3)physics.MoveForces.normalized).normalized;
                physics.AddForce(separationForce, averageDirection);
            }
        }

        private void OnEnable()
        {
            TryRegister();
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