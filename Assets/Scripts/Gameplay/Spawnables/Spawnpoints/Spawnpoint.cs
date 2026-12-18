using System;
using System.Collections.Generic;
using UnityEngine;
using VContainer;
using VContainer.Unity;
using Zeke.TeamSystem;

public abstract class Spawnpoint : MonoBehaviour, IWeighted
{
    [Header("Filter")]
    [SerializeField] private List<Spawnable> exclude;
    [SerializeField] private List<Spawnable> include;
    [SerializeField] private bool fillInclude = true;

    [field: Header("Settings")]
    [field: SerializeField] public int Weight { get; private set; } = 100;

    [Header("Spawning")]
    [SerializeField] protected Teams team;
    [SerializeField] protected LayerMask blockLayers;

    protected readonly List<Collider2D> hits = new List<Collider2D>();

    protected IObjectResolver resolver;

    public abstract GameObject Spawn(GameObject prefab);

    public abstract GameObject Spawn(GameObject prefab, Transform parent);

    [Inject]
    public void Construct(IObjectResolver resolver)
    {
        this.resolver = resolver;
    }

    protected GameObject Spawn(GameObject prefab, Vector3 position, Quaternion rotation, Transform parent)
    {
        return resolver.Instantiate(prefab, position, rotation, parent);
    }

    public void ProcessBlockedState(Action<bool> onFinishedProcessing)
    {
        ContactFilter2D contactFilter = new ContactFilter2D() { layerMask = blockLayers, useLayerMask = true };
        ProcessBlockState(onFinishedProcessing, contactFilter);
    }

    public bool TryGetSpawnPositionImmediately(out Vector3 position)
    {
        ContactFilter2D contactFilter = new ContactFilter2D() { layerMask = blockLayers, useLayerMask = true };
        return TryGetSpawnPositionImmediately(out position, contactFilter);
    }

    protected abstract bool TryGetSpawnPositionImmediately(out Vector3 position, ContactFilter2D contactFilter);

    protected abstract void ProcessBlockState(Action<bool> onFinishedProcessing, ContactFilter2D contactFilter);

    public bool Includes(Spawnable waveSpawnable)
    {
        return fillInclude && !exclude.Contains(waveSpawnable) || !fillInclude && include.Contains(waveSpawnable);
    }

    public bool Excludes(Spawnable waveSpawnable)
    {
        return !Includes(waveSpawnable);
    }
}