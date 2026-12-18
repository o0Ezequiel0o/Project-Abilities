using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameLevelInstance : MonoBehaviour
{
    [field: SerializeField] public Collider2D BoundsCollider { get; private set; }
    [field: SerializeField] public MapGenerator MapGenerator { get; private set; }
    [SerializeField] private List<Spawnpoint> spawnpoints = new List<Spawnpoint>();

    public IReadOnlyList<Spawnpoint> Spawnpoints => spawnpoints;
    public Scene Scene => gameObject.scene;
}