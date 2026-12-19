using UnityEngine;

[CreateAssetMenu(fileName = "Spawn Director Global Settings", menuName = "Spawn Director Global Settings", order = 1)]
public class SpawnDirectorGlobalSettings : ScriptableObject
{
    [Header("Settings")]
    [field: SerializeField] public float StartingPoints { get; private set; } = 10f;

    [field: Header("Points per Second")]
    [field: SerializeField] public float BasePointGeneration { get; private set; } = 1f;
    [field: SerializeField] public float PointGenerationDifficultyRatio { get; private set; } = 1f;

    [field: Header("Spawning")]
    [field: SerializeField] public int MaxAliveSpawnables { get; private set; } = 1000;
}