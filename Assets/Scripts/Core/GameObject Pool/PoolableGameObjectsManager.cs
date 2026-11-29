using System.Collections.Generic;
using UnityEngine;

namespace Zeke.Core.PoolableGameObjects 
{
    public static class PoolableGameObjectsManager
    {
        private static readonly HashSet<PoolableGameObject> poolableGameObjects = new HashSet<PoolableGameObject>(256);

        public static void MarkPoolableForDestroy(PoolableGameObject poolableGameObject)
        {
            if (poolableGameObjects.Contains(poolableGameObject)) return;

            poolableGameObject.OnRelease += DestroyPoolable;
            poolableGameObject.OnDestroyed += UnmarkPoolableForDestroy;

            poolableGameObjects.Add(poolableGameObject);
        }

        public static void UnmarkPoolableForDestroy(PoolableGameObject poolableGameObject)
        {
            if (!poolableGameObjects.Contains(poolableGameObject)) return;

            poolableGameObjects.Remove(poolableGameObject);
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        public static void Clear()
        {
            poolableGameObjects.Clear();
        }

        private static void DestroyPoolable(PoolableGameObject poolableGameObject)
        {
            poolableGameObjects.Remove(poolableGameObject);
            GameObject.Destroy(poolableGameObject.gameObject);
        }
    }
}