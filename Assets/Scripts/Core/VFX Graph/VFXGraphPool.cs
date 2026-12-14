using System.Collections.Generic;
using UnityEngine;
using VContainer;
using Zeke.PoolableGameObjects;

namespace Zeke.VFX
{
    public class VFXGraphPool : MonoBehaviour
    {
        private readonly Dictionary<VFXPooledBase, GameObjectPool<VFXPooledBase>> pools = new Dictionary<VFXPooledBase, GameObjectPool<VFXPooledBase>>();

        private IObjectResolver resolver;

        [Inject]
        public void Construct(IObjectResolver resolver)
        {
            this.resolver = resolver;
        }

        public T Get<T>(T prefab) where T : VFXPooledBase
        {
            if (!pools.TryGetValue(prefab, out GameObjectPool<VFXPooledBase> pool))
            {
                pool = resolver.CreatePool<VFXPooledBase>();
                pools.Add(prefab, pool);
            }

            return (T)pool.Get(prefab);
        }
    }
}