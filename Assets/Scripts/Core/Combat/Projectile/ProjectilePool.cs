using System.Collections.Generic;
using UnityEngine;
using VContainer;
using Zeke.PoolableGameObjects;

namespace Zeke.Projectiles
{
    public class ProjectilePool : MonoBehaviour
    {
        private readonly Dictionary<Projectile, GameObjectPool<Projectile>> projectiles = new Dictionary<Projectile, GameObjectPool<Projectile>>();

        private IObjectResolver resolver;

        [Inject]
        public void Construct(IObjectResolver resolver)
        {
            this.resolver = resolver;
        }

        public T Get<T>(T prefab) where T : Projectile
        {
            if (!projectiles.TryGetValue(prefab, out GameObjectPool<Projectile> pool))
            {
                pool = resolver.CreatePool<Projectile>();
                projectiles.Add(prefab, pool);
            }

            return (T)pool.Get(prefab, transform);
        }

        public void ClearAll()
        {
            foreach (var pool in projectiles.Values)
            {
                pool.Clear();
            }
            projectiles.Clear();
        }

        private void OnDestroy()
        {
            ClearAll();
        }
    }
}