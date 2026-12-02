using System.Collections.Generic;
using UnityEngine;
using Zeke.EventSystem;

public class SpawnableSpawner : MonoBehaviour
{
    [SerializeField] private List<Character> characters;
    [SerializeField] private Spawnpoint spawnpoint;

    [Space]

    [SerializeField] private bool ignoreBlocked;

    private void Start()
    {
        for (int i = 0; i < characters.Count; i++)
        {
            SpawnCharacter(characters[i]);
        }
    }

    private void SpawnCharacter(Character character)
    {
        if (spawnpoint == null)
        {
            Debug.LogWarning("There are no avaible spawnpoints");
        }
        else
        {
            spawnpoint.ProcessBlockedState((blocked) => OnSpawnPointProcessed(character, spawnpoint, blocked));
        }
    }

    private void OnSpawnPointProcessed(Character character, Spawnpoint spawnpoint, bool blocked)
    {
        if (blocked && !ignoreBlocked)
        {
            Debug.LogWarning("Spawnpoint is blocked");
        }
        else
        {
            SpawnCharacter(character, spawnpoint);
        }
    }

    private void SpawnCharacter(Character character, Spawnpoint spawnpoint)
    {
        GameObject characterInstance = spawnpoint.Spawn(character.Prefab, transform);

        if (!characterInstance.TryGetComponent(out DestroyEventTracker destroyEventTracker))
        {
            destroyEventTracker = characterInstance.AddComponent<DestroyEventTracker>();
        }

        destroyEventTracker.OnDestroyed += (_) => GlobalEventBus.Invoke(new SpawnableDestroyEvent(characterInstance));
        GlobalEventBus.Invoke(new SpawnableSpawnedEvent(characterInstance));
    }
}