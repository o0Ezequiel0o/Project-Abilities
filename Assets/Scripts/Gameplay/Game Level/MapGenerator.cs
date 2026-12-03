using System;
using System.Collections.Generic;
using UnityEngine;
using VContainer;
using VContainer.Unity;
using Zeke.Graph;

public class MapGenerator : MonoBehaviour
{
    [Header("Generation")]
    [SerializeField] private int spawnCredits;
    [SerializeField] private List<MapObject> mapObjects;
    [SerializeField] private List<RequiredMapObjects> requiredMapObjects;

    [Header("Grid Dimentions")]
    public Vector2 gridWorldSize;
    public float nodeDiameter;

    [Header("Grid Colliders")]
    public LayerMask blockLayer;
    public LayerMask boundsLayer;
    public int erosionIterations;

    [Header("Grid Debug")]
    public bool drawGizmos;

    public Graph Graph => graph;
    public bool LootGenerated => generated;

    public event Action OnLootGenerated;

    private Graph graph;
    private bool generated;

    private int currentSpawnCredits = 0;

    private IObjectResolver resolver;

    private readonly List<MapObject> affordableMapObjects = new List<MapObject>();

    [Inject]
    public void Construct(IObjectResolver resolver)
    {
        this.resolver = resolver;
    }

    private void Awake()
    {
        currentSpawnCredits = spawnCredits;

        CreateGraph();
        GenerateMapObjects();
    }

    private void GenerateMapObjects()
    {
        affordableMapObjects.AddRange(mapObjects);

        SpawnRequiredMapObjects();

        while (affordableMapObjects.Count > 0)
        {
            SpawnRandomMapObject();
        }

        generated = true;
        OnLootGenerated?.Invoke();
    }

    private void SpawnRandomMapObject()
    {
        MapObject mapObject = WeightedSelect.SelectElement(affordableMapObjects);

        if (mapObject.Cost > currentSpawnCredits)
        {
            affordableMapObjects.Remove(mapObject);
            return;
        }

        List<Graph.Area> areas = graph.GetValidAreas(mapObject.Area);
        
        if (areas.Count <= 0)
        {
            affordableMapObjects.Remove(mapObject);
            return;
        }

        Graph.Area area = areas[UnityEngine.Random.Range(0, areas.Count)];
        SpawnMapObject(area, mapObject);
    }

    private void SpawnRequiredMapObjects()
    {
        for (int i = 0; i < requiredMapObjects.Count; i++)
        {
            for (int j = 0; j < requiredMapObjects[i].amount; j++)
            {
                MapObject mapObject = requiredMapObjects[i].mapSpawnable;
                List<Graph.Area> areas = graph.GetValidAreas(mapObject.Area);

                if (areas.Count <= 0)
                {
                    Debug.LogWarning($"Can't spawn required spawnable {mapObject.name}", mapObject);
                    return;
                }

                Graph.Area area = areas[UnityEngine.Random.Range(0, areas.Count)];
                SpawnMapObject(area, mapObject);
            }
        }
    }

    private void SpawnMapObject(Graph.Area area, MapObject mapObject)
    {
        resolver.Instantiate(mapObject.Prefab, area.center, Quaternion.identity, transform);
        currentSpawnCredits -= mapObject.Cost;
        graph.BlockArea(area);
    }

    private void CreateGraph()
    {
        graph = new Graph(transform.position, blockLayer, boundsLayer, erosionIterations, gridWorldSize, nodeDiameter);
    }

    private void OnDrawGizmosSelected()
    {
        if (!drawGizmos || !Application.isPlaying || graph == null) return;
        graph.DrawGizmos();
    }

    [Serializable]
    private struct RequiredMapObjects
    {
        public MapObject mapSpawnable;
        public int amount;
    }
}