using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Zeke.PoolableGameObjects
{
    public static class ObjectResolverPoolExtensions
    {
        public static GameObjectPool<T> CreatePool<T>(this IObjectResolver resolver) where T : Component
        {
            return new GameObjectPool<T>((prefab, position, rotation, parent) => resolver.Instantiate(prefab, position, rotation, parent));
        }
    }
}