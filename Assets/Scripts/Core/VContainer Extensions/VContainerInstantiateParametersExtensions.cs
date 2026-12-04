using UnityEngine;
using VContainer;
using VContainer.Unity;

public static class VContainerInstantiateParametersExtensions
{
    public static GameObject Instantiate(this IObjectResolver resolver, GameObject prefab, InstantiateParameters parameters)
    {
        GameObject instance = Object.Instantiate(prefab, parameters);
        resolver.InjectGameObject(instance);
        return instance;
    }

    public static GameObject Instantiate(this IObjectResolver resolver, GameObject prefab, Vector3 position, Quaternion rotation, InstantiateParameters parameters)
    {
        GameObject instance = Object.Instantiate(prefab, position, rotation, parameters);
        resolver.InjectGameObject(instance);
        return instance;
    }

    public static T Instantiate<T>(this IObjectResolver resolver, T prefab, InstantiateParameters parameters) where T : Component
    {
        T instance = Object.Instantiate(prefab, parameters);
        resolver.InjectGameObject(instance.gameObject);
        return instance;
    }

    public static T Instantiate<T>(this IObjectResolver resolver, T prefab, Vector3 position, Quaternion rotation, InstantiateParameters parameters) where T : Component
    {
        T instance = Object.Instantiate(prefab, position, rotation, parameters);
        resolver.InjectGameObject(instance.gameObject);
        return instance;
    }
}