using System.Collections.Generic;
using UnityEngine;

namespace Zeke.Entities
{
    public class EntitySeparationController : MonoBehaviour
    {
        [Tooltip("Each group is equal to 1 more frame to iterate all entities.\nRecommended: 3")]
        [SerializeField, Min(1)] private int groups = 3;

        private List<EntitySeparation>[] updateBuckets;

        public IReadOnlyDictionary<Collider2D, Transform> CachedTransforms => cachedTransforms;

        public float ForceMultiplier => 1f * updateBuckets.Length;

        private int currentBucketIndex = 0;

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
        public void Unregister(EntitySeparation entity, int bucketIndex)
        {
            if (bucketIndex >= 0 && bucketIndex < updateBuckets.Length)
            {
                cachedTransforms.Remove(entity.GetComponent<Collider2D>());
                updateBuckets[bucketIndex].Remove(entity);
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

            for (int i = 0; i < currentBucket.Count; i++)
            {
                if (currentBucket[i] != null)
                {
                    currentBucket[i].UpdateSeparation();
                }
            }

            currentBucketIndex = (currentBucketIndex + 1) % updateBuckets.Length;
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