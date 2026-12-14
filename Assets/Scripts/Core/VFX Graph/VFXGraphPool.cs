using System.Collections.Generic;
using UnityEngine;
using VContainer;
using Zeke.PoolableGameObjects;

namespace Zeke.VFX
{
    public class VFXGraphPool : MonoBehaviour
    {
        private readonly Dictionary<VFXBase, GameObjectPool<VFXBase>> pools = new Dictionary<VFXBase, GameObjectPool<VFXBase>>();

        private IObjectResolver resolver;

        [Inject]
        public void Construct(IObjectResolver resolver)
        {
            this.resolver = resolver;
        }

        public T Get<T>(T prefab) where T : VFXBase
        {
            if (!pools.TryGetValue(prefab, out GameObjectPool<VFXBase> pool))
            {
                pool = resolver.CreatePool<VFXBase>();
                pools.Add(prefab, pool);
            }

            return (T)pool.Get(prefab, transform);
        }

        private void OnDestroy()
        {
            foreach(GameObjectPool<VFXBase> pool in pools.Values)
            {
                pool.Clear();
            }

            pools.Clear();
        }
    }
}