using System.Collections.Generic;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

namespace Zeke.Entities
{
    public class EntitySeparationController : MonoBehaviour
    {
        [Tooltip("Each group is equal to 1 more physics step to iterate all entities.\nRecommended: 3")]
        [SerializeField, Min(1)] private int groups = 3;

        [SerializeField] private int initialCapacity = 512;

        private readonly List<EntitySeparation> entities = new List<EntitySeparation>(512);
        private readonly Dictionary<EntitySeparation, int> entityToIndex = new Dictionary<EntitySeparation, int>(512);
        private List<EntitySeparation>[] updateBuckets;
        private int currentBucketIndex;

        private NativeParallelMultiHashMap<int2, int> spatialGrid;
        private NativeArray<float2> positions;
        private NativeArray<byte> activeFlags;
        private NativeArray<float> separationDistances;

        private NativeArray<int> bucketEntityIndices;
        private NativeArray<float2> outVectors;
        private NativeArray<float> outMaxWeights;

        private const int minArrayCapacity = 16;
        private const float minSepDistance = 0.01f;

        private void Awake()
        {
            updateBuckets = new List<EntitySeparation>[groups];

            for (int i = 0; i < groups; i++)
            {
                updateBuckets[i] = new List<EntitySeparation>(initialCapacity / groups + minArrayCapacity);
            }

            int capacity = math.max(minArrayCapacity, math.ceilpow2(initialCapacity));

            //Create the arrays which map every value of EntitySeparation to an Array.
            //Allocator
            //Persistent: In memory until called Dispose.
            //Temp: After one frame.
            //TempJob: Must be freed in 4 frames or it logs a warning (bro just don't leak the memory).
            spatialGrid = new NativeParallelMultiHashMap<int2, int>(capacity, Allocator.Persistent);
            positions = new NativeArray<float2>(capacity, Allocator.Persistent);

            //is the entity active?
            activeFlags = new NativeArray<byte>(capacity, Allocator.Persistent);
            separationDistances = new NativeArray<float>(capacity, Allocator.Persistent);

            int bucketCapacity = math.max(minArrayCapacity, capacity / groups + minArrayCapacity);

            //Stores the index of entities that will be processed this buckets.
            bucketEntityIndices = new NativeArray<int>(bucketCapacity, Allocator.Persistent);

            //Output for current processed bucket.
            outVectors = new NativeArray<float2>(bucketCapacity, Allocator.Persistent);
            outMaxWeights = new NativeArray<float>(bucketCapacity, Allocator.Persistent);
        }

        private void OnDestroy()
        {
            //Dispose all of the umanaged memory.
            if (spatialGrid.IsCreated) spatialGrid.Dispose();
            if (positions.IsCreated) positions.Dispose();
            if (activeFlags.IsCreated) activeFlags.Dispose();
            if (separationDistances.IsCreated) separationDistances.Dispose();
            if (bucketEntityIndices.IsCreated) bucketEntityIndices.Dispose();
            if (outVectors.IsCreated) outVectors.Dispose();
            if (outMaxWeights.IsCreated) outMaxWeights.Dispose();
        }

        public int Register(EntitySeparation entity)
        {
            //Check if the entity has an index (is registered).
            if (entityToIndex.ContainsKey(entity))
            {
                throw new System.Exception($"Entity {entity.name} cannot be registered twice.");
            }

            //We give it the index of the count for registered entities (so it's never duplicate).
            int index = entities.Count;

            //We add it both to entities and entity to index to map entities to the index.
            entities.Add(entity);
            entityToIndex.Add(entity, index);

            //We get the smallest bucket to spread fairly the processing.
            int targetBucket = GetSmallestBucketIndex();
            updateBuckets[targetBucket].Add(entity);

            return targetBucket;
        }

        //Opposite of registering basically.
        public void Unregister(EntitySeparation entity, int bucketIndex)
        {
            if (bucketIndex >= 0 && bucketIndex < updateBuckets.Length)
            {
                List<EntitySeparation> bucket = updateBuckets[bucketIndex];
                for (int i = bucket.Count - 1; i >= 0; i--)
                {
                    if (bucket[i] == entity)
                    {
                        int lastBucketIdx = bucket.Count - 1;
                        bucket[i] = bucket[lastBucketIdx];
                        bucket.RemoveAt(lastBucketIdx);
                        break;
                    }
                }
            }

            if (entityToIndex.TryGetValue(entity, out int index))
            {
                int lastIndex = entities.Count - 1;
                EntitySeparation lastEntity = entities[lastIndex];

                entities[index] = lastEntity;
                entityToIndex[lastEntity] = index;

                entities.RemoveAt(lastIndex);
                entityToIndex.Remove(entity);
            }
        }

        //Main thread is locked while the job process so nothing can unsubscribe or subscribe while the jobs are being processed.
        private void FixedUpdate()
        {
            //Check if updateBuckets is null or if the length is 0.
            if (updateBuckets == null || updateBuckets.Length == 0) return;

            //Get the total amount of entities currently registered.
            int totalCount = entities.Count;

            //Get the current bucket to process this frame.
            List<EntitySeparation> currentBucket = updateBuckets[currentBucketIndex];

            //Move to next bucket for next frame.
            currentBucketIndex = (currentBucketIndex + 1) % updateBuckets.Length;

            int bucketCount = currentBucket.Count;
            if (totalCount == 0 || bucketCount == 0) return;

            //Ensure we have enough capacity (for registered entities and the bucket)
            EnsureEntityCapacity(totalCount);
            EnsureBucketCapacity(bucketCount);

            UpdateRegisteredEntityValues(out float maxSeparationDistance);
            MapActiveEntitiesToActiveBucket(currentBucket, out int activeBucketCount);

            //If there are no active entities we just return.
            if (activeBucketCount == 0) return;

            //We clear the spatial grid entries and keep memory / capacity the same.
            spatialGrid.Clear();

            //Cell size scales with the maxSeparationDistance, the more separationDistance we have the longer distance we have to check.
            float invCellSize = 1f / maxSeparationDistance;

            //We create a job, we pass the the data from all entities
            HashEntitiesJob hashJob = new HashEntitiesJob
            {
                Positions = positions,
                Active = activeFlags,
                InvCellSize = invCellSize,

                //ParallelWriter lets multiple jobs edit the same NativeParallelMultiHashMap.
                Grid = spatialGrid.AsParallelWriter()
            };

            //We get the handle back, which is used to make other jobs wait for this one to be finished (chaining), etc. (See Documentation)
            ///The first argument passes the amount to iterate <see cref="HashEntitiesJob.Execute(int)"/> The 64 is maximum amount per batch for the job;
            
            //Each thread can do one batch a time, up to our cap of 64 per batch, each job can have more than 1 batch and each batch is assigned to one thread.
            //If there is more batches than threads, the remaining batches continues when the thread is finished with it's current batch.

            JobHandle hashHandle = hashJob.Schedule(totalCount, 64);

            //Separation job to calculate the force vectors applied.
            EntitySeparationJob sepJob = new EntitySeparationJob
            {
                BucketEntityIndices = bucketEntityIndices,
                Positions = positions,
                SeparationDistances = separationDistances,
                Grid = spatialGrid.AsReadOnly(),
                InvCellSize = invCellSize,
                OutVectors = outVectors,
                OutMaxWeights = outMaxWeights
            };

            //Separation job is chained to hashHandle, so it only starts once that one finishes.
            JobHandle sepHandle = sepJob.Schedule(activeBucketCount, 32, hashHandle);

            //Complete() blocks the main thread (RIGHT HERE) until it has completed the job (all the chain basically).
            //We do this here because we don't want the job to exit the FixedUpdate scope and break anything else.
            sepHandle.Complete();

            //Iterate the activeBucketCount (the one we just processed on all the jobs.)
            for (int i = 0; activeBucketCount > i; i++)
            {
                //we get the REAL mapped index (the one of Registered Entities)
                int denseIndex = bucketEntityIndices[i];

                //we get the output vector for that entity
                float2 vec = outVectors[i];

                //we apply the separation now that it was processed and we retrieved it.
                entities[denseIndex].ApplySeparation(new Vector2(vec.x, vec.y), outMaxWeights[i]);
            }
        }

        private void UpdateRegisteredEntityValues(out float maxSeparationDistance)
        {
            maxSeparationDistance = minSepDistance;

            //We cache all the data from all entities
            //TotalCount is the cached registered entities count.
            for (int i = 0; entities.Count > i; i++)
            {
                //Store the current entity temporaly;
                EntitySeparation entity = entities[i];

                //If the entity is null or not enabled, skip it.
                if (entity == null || !entity.isActiveAndEnabled)
                {
                    activeFlags[i] = 0;
                    continue;
                }

                //Get the CachedTransform from EntitySeparation.
                //Cache all the data from the entity in the arrays.
                Vector3 pos = entity.CachedTransform.position;
                positions[i] = new float2(pos.x, pos.y);
                activeFlags[i] = 1;

                float sepDist = entity.SeparationDistance;
                separationDistances[i] = sepDist;

                //Check if that separationDistance is the new maxSeparationDistance
                //It will be later used for the max grid size.
                if (sepDist > maxSeparationDistance)
                {
                    maxSeparationDistance = sepDist;
                }
            }
        }

        private void MapActiveEntitiesToActiveBucket(List<EntitySeparation> bucket, out int activeCount)
        {
            activeCount = 0;

            for (int i = 0; bucket.Count > i; i++)
            {
                EntitySeparation entity = bucket[i];

                //We check again because the cached flag index is not based on the bucket list unlike the registered list (which contains all entities).
                //We also check for entity.ShouldSeparate.
                if (entity == null || !entity.isActiveAndEnabled || !entity.ShouldSeparate)
                {
                    continue;
                }

                //We get get the mapped index of the entity from the registered list.
                if (entityToIndex.TryGetValue(entity, out int denseIndex))
                {
                    //we give the mapped index to the active bucket array.
                    bucketEntityIndices[activeCount] = denseIndex;

                    //We increase the count of the active bucket (for the size).
                    activeCount++;
                }
            }
        }

        private void EnsureEntityCapacity(int needed)
        {
            //We get the closest power of 2 to increase the capacity in all cases, if needed is higher than the capacity.

            if (positions.Length >= needed)
            {
                if (needed > spatialGrid.Capacity)
                {
                    spatialGrid.Capacity = math.ceilpow2(needed);
                }

                return;
            }

            int newCap = math.ceilpow2(needed);

            //We dispose the array values so we can create a new bigger one.
            positions.Dispose();
            activeFlags.Dispose();
            separationDistances.Dispose();

            //Same as explained in Awake.
            positions = new NativeArray<float2>(newCap, Allocator.Persistent);
            activeFlags = new NativeArray<byte>(newCap, Allocator.Persistent);
            separationDistances = new NativeArray<float>(newCap, Allocator.Persistent);

            //Same as explained in Awake.
            if (newCap > spatialGrid.Capacity)
            {
                spatialGrid.Capacity = newCap;
            }
        }


        //Same as EnsureEntityCapacity
        private void EnsureBucketCapacity(int needed)
        {
            if (bucketEntityIndices.Length >= needed) return;

            int newCap = math.ceilpow2(needed);

            bucketEntityIndices.Dispose();
            outVectors.Dispose();
            outMaxWeights.Dispose();

            bucketEntityIndices = new NativeArray<int>(newCap, Allocator.Persistent);
            outVectors = new NativeArray<float2>(newCap, Allocator.Persistent);
            outMaxWeights = new NativeArray<float>(newCap, Allocator.Persistent);

        }

        //We get the samlles bucket for the entity so the frames have them spread equally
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

    [BurstCompile]
    public struct HashEntitiesJob : IJobParallelFor
    {
        [ReadOnly] public NativeArray<float2> Positions;
        [ReadOnly] public NativeArray<byte> Active;
        [ReadOnly] public float InvCellSize;
        [WriteOnly] public NativeParallelMultiHashMap<int2, int>.ParallelWriter Grid;

        //Execute(int index) runs once for every index from 0 to totalCount - 1 (grouped into batches of up to 64 per inner loop).
        public void Execute(int index)
        {
            //if the entity is not active or null we continue.
            if (Active[index] == 0) return;

            //Use Math instead of Mathf according to everyone because it's more optimized.
            int2 cell = (int2)math.floor(Positions[index] * InvCellSize);

            //we add that cell to the grid with the mapped entity index.
            Grid.Add(cell, index);
        }
    }

    //Separation Job for the ative bucket.
    [BurstCompile]
    public struct EntitySeparationJob : IJobParallelFor
    {
        [ReadOnly] public NativeArray<int> BucketEntityIndices;
        [ReadOnly] public NativeArray<float2> Positions;
        [ReadOnly] public NativeArray<float> SeparationDistances;
        [ReadOnly] public NativeParallelMultiHashMap<int2, int>.ReadOnly Grid;
        [ReadOnly] public float InvCellSize;

        [WriteOnly] public NativeArray<float2> OutVectors;
        [WriteOnly] public NativeArray<float> OutMaxWeights;

        public void Execute(int i)
        {
            //entity index
            int self = BucketEntityIndices[i];

            //entity position
            float2 pos = Positions[self];

            //entity separation distance
            float sepDist = SeparationDistances[self];

            //entity separation squared distance
            float sepDistSqr = sepDist * sepDist;

            //grid is mapped by position, so to get ours we need to convert it from world space to grid cell.
            int2 center = (int2)math.floor(pos * InvCellSize);

            //the direction we are pushed away to.
            float2 sepVec = float2.zero;

            //the max weight.
            float maxWeight = 0f;

            //we iterate the 8 posible neighbour cells. (and our own)
            for (int dx = -1; dx <= 1; dx++)
            {
                for (int dy = -1; dy <= 1; dy++)
                {
                    //get the position of the neighbour cell.
                    int2 cell = center + new int2(dx, dy);

                    //check if that cells exists. Outputs the other entity index, and the iterator for the SAME ENTITIES in the SAME CELL.
                    if (!Grid.TryGetFirstValue(cell, out int other, out NativeParallelMultiHashMapIterator<int2> it))
                    {
                        continue;
                    }

                    do
                    {
                        //If this is the current entity we continue
                        if (other == self) continue;

                        float2 diff = pos - Positions[other];

                        //Vector2.sqrMagnitude basically but with Math and float2
                        float distSqr = math.lengthsq(diff);

                        //Check if the distance is more than 0.
                        //Check if distance is less than the separation distance (squared) basically radius, because spatialGrid cells are squares.
                        if (distSqr > 0.00000001f && distSqr < sepDistSqr)
                        {
                            //Get the squared distance
                            float dist = math.sqrt(distSqr);

                            //Get the weight which is basically the force multiplier.
                            float weight = 1f - (dist / sepDist);

                            //Use the strongest weight.
                            if (weight > maxWeight) maxWeight = weight;
                            sepVec += (diff / dist) * weight;
                        }
                    }
                    while (Grid.TryGetNextValue(out other, ref it));
                    //We repeat while there are entities in the same cell.
                }
            }

            //We output the separation vector and multiplier for this entity
            OutVectors[i] = sepVec;
            OutMaxWeights[i] = maxWeight;
        }
    }
}