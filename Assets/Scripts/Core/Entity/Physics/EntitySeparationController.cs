using System.Collections.Generic;
using UnityEngine;

namespace Zeke.Entities
{
    public class EntitySeparationController : MonoBehaviour
    {
        [Tooltip("Each group is equal to 1 more frame to iterate all entities.\nRecommended: 3")]
        [SerializeField, Min(1)] private int groups = 3;

        [Space]

        [SerializeField] private LayerMask entityLayer;
        [SerializeField] private LayerMask objectLayer;

        private List<EntitySeparation>[] updateBuckets;

        private LayerMask Layers => entityLayer | objectLayer;

        private int currentBucketIndex = 0;

        private readonly List<Collider2D> hits = new List<Collider2D>(128);
        private readonly Dictionary<Collider2D, Transform> cachedTransforms = new Dictionary<Collider2D, Transform>(256);

        /// <summary>
        /// Registers a new entity into the bucket that currently has the fewest entities.
        /// </summary>
        public int Register(EntitySeparation entity)
        {
            int targetBucket = GetSmallestBucketIndex();

            cachedTransforms.Add(entity.GetComponent<Collider2D>(), entity.transform);
            updateBuckets[targetBucket].Add(entity);

            return targetBucket;
        }

        /// <summary>
        /// Removes the entity from the registered bucket.
        /// </summary>
        public void Unregister(EntitySeparation entity)
        {
            int bucketIndex = entity.BucketIndex;

            if (bucketIndex >= 0 && bucketIndex < updateBuckets.Length)
            {
                cachedTransforms.Remove(entity.GetComponent<Collider2D>());
                updateBuckets[bucketIndex].Remove(entity);
                entity.BucketIndex = -1;
            }
        }

        private void Awake()
        {
            updateBuckets = new List<EntitySeparation>[groups];

            for (int i = 0; i < groups; i++)
            {
                updateBuckets[i] = new List<EntitySeparation>(500);
            }
        }

        private void FixedUpdate()
        {
            if (updateBuckets == null || updateBuckets.Length == 0) return;

            List<EntitySeparation> currentBucket = updateBuckets[currentBucketIndex];

            if (currentBucket != null)
            {
                UpdateSeparation(currentBucket);
            }

            currentBucketIndex = (currentBucketIndex + 1) % updateBuckets.Length;
        }

        private void UpdateSeparation(List<EntitySeparation> entities)
        {
            for (int i = 0; i < entities.Count; i++)
            {
                EntitySeparation entity = entities[i];

                if (entity.Physics.MoveForces == Vector2.zero) continue;
                if (entity.EntityMove.MoveDirection == Vector2.zero) continue;

                Vector3 position = entity.CachedTransform.position;

                ContactFilter2D contactFilter = new ContactFilter2D() { layerMask = Layers, useLayerMask = true };
                int count = Physics2D.OverlapCircle(position, entity.SeparationDistance, contactFilter, hits);

                Vector3 averageDirection = Vector3.zero;

                for (int x = 0; x < count; x++)
                {
                    Vector3 neighborPosition;

                    if (cachedTransforms.TryGetValue(hits[x], out Transform neighbor))
                    {
                        neighborPosition = neighbor.position;
                    }
                    else
                    {
                        neighborPosition = hits[x].ClosestPoint(position);
                    }

                    averageDirection += (position - neighborPosition).normalized;
                }

                if (averageDirection != Vector3.zero)
                {
                    averageDirection = (averageDirection + (Vector3)entity.Physics.MoveForces.normalized).normalized;
                    entity.Physics.AddForce(entity.SeparationForce, averageDirection);
                }
            }
        }

        private int GetSmallestBucketIndex()
        {
            int smallestIndex = 0;
            int smallestCount = int.MaxValue;

            for (int i = 0; i < updateBuckets.Length; i++)
            {
                if (updateBuckets[i].Count < smallestCount)
                {
                    smallestCount = updateBuckets[i].Count;
                    smallestIndex = i;
                }
            }
            return smallestIndex;
        }
    }
}