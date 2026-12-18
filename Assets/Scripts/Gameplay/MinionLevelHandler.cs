using System.Collections.Generic;
using UnityEngine;
using VContainer;
using Zeke.Entities;

public class MinionLevelHandler : MonoBehaviour
{
    [SerializeField] private RunLevelHandler runLevelHandler;
    [SerializeField] private float fallbackRadius = 1.5f;

    private readonly List<Spawnpoint> checkedSpawnpoints = new List<Spawnpoint>(8);
    private readonly List<EntityOwnership> entitiesOwnedLeft = new List<EntityOwnership>(64);

    private IPlayerProvider playerProvider;
    private RunLevelHandler.LevelLoadedEvent pendingLoadEvent;
    private MapGenerator subscribedMapGenerator;

    [Inject]
    public void Construct(IPlayerProvider playerProvider)
    {
        this.playerProvider = playerProvider;
    }

    private void OnEnable()
    {
        if (runLevelHandler != null)
        {
            runLevelHandler.OnLoadedLevel += OnLevelLoaded;
        }
    }

    private void OnDisable()
    {
        UnsubscribeFromMapGenerator();

        if (runLevelHandler != null)
        {
            runLevelHandler.OnLoadedLevel -= OnLevelLoaded;
        }
    }

    private void OnLevelLoaded(RunLevelHandler.LevelLoadedEvent @event)
    {
        UnsubscribeFromMapGenerator();

        FilterAndDestroyNonAllyMinions();

        if (entitiesOwnedLeft.Count == 0 || @event.levelInstance == null) return;

        pendingLoadEvent = @event;
        MapGenerator mapGenerator = @event.levelInstance.MapGenerator;

        if (mapGenerator == null || mapGenerator.LootGenerated)
        {
            ProcessRemainingMinions(pendingLoadEvent);
        }
        else
        {
            subscribedMapGenerator = mapGenerator;
            subscribedMapGenerator.OnLootGenerated += OnLootGenerated;
        }
    }

    private void OnLootGenerated()
    {
        UnsubscribeFromMapGenerator();

        if (this == null || !isActiveAndEnabled || pendingLoadEvent.levelInstance == null) return;

        ProcessRemainingMinions(pendingLoadEvent);
    }

    private void UnsubscribeFromMapGenerator()
    {
        if (subscribedMapGenerator != null)
        {
            subscribedMapGenerator.OnLootGenerated -= OnLootGenerated;
            subscribedMapGenerator = null;
        }
    }

    private GameObject GetPlayerObject()
    {
        if (playerProvider == null || playerProvider.LocalPlayer == null) return null;
        return playerProvider.LocalPlayer.gameObject;
    }

    private void FilterAndDestroyNonAllyMinions()
    {
        entitiesOwnedLeft.Clear();
        entitiesOwnedLeft.AddRange(FindObjectsByType<EntityOwnership>(FindObjectsInactive.Exclude));

        GameObject playerObject = GetPlayerObject();

        for (int i = entitiesOwnedLeft.Count - 1; i >= 0; i--)
        {
            EntityOwnership ownership = entitiesOwnedLeft[i];

            if (ownership == null)
            {
                entitiesOwnedLeft.RemoveAt(i);
                continue;
            }

            GameObject ownedEntity = ownership.gameObject;

            if (playerObject == null || ownership.Owner != playerObject || !ownedEntity.TryGetComponent(out EntityTypeIdentifier entityType) || entityType.Type != EntityType.Minion)
            {
                Destroy(ownedEntity);
                entitiesOwnedLeft.RemoveAt(i);
            }
        }
    }

    private void ProcessRemainingMinions(RunLevelHandler.LevelLoadedEvent @event)
    {
        GameObject playerObject = GetPlayerObject();

        for (int i = entitiesOwnedLeft.Count - 1; i >= 0; i--)
        {
            EntityOwnership ownership = entitiesOwnedLeft[i];
            if (ownership == null || ownership.gameObject == null)
            {
                entitiesOwnedLeft.RemoveAt(i);
            }
            else if (playerObject == null)
            {
                Destroy(ownership.gameObject);
                entitiesOwnedLeft.RemoveAt(i);
            }
        }

        if (entitiesOwnedLeft.Count == 0) return;

        IReadOnlyList<Spawnpoint> spawnpoints = @event.levelInstance.Spawnpoints;
        checkedSpawnpoints.Clear();

        if (spawnpoints != null && spawnpoints.Count > 0)
        {
            checkedSpawnpoints.AddRange(spawnpoints);
            ProcessRelocation();
        }
        else
        {
            Debug.LogWarning($"Can't relocate ally minions, no spawnpoints detected in level '{@event.gameLevel.name}'. Falling back to player position.");
        }

        if (entitiesOwnedLeft.Count > 0)
        {
            FallbackRelocateToPlayer(playerObject);
        }
    }

    private void ProcessRelocation()
    {
        for (int i = entitiesOwnedLeft.Count - 1; i >= 0; i--)
        {
            bool relocated = false;

            while (checkedSpawnpoints.Count > 0)
            {
                int randomIndex = Random.Range(0, checkedSpawnpoints.Count);
                Spawnpoint randomSpawnpoint = checkedSpawnpoints[randomIndex];

                if (randomSpawnpoint.TryGetSpawnPositionImmediately(out Vector3 spawnPosition))
                {
                    GameObject entity = entitiesOwnedLeft[i].gameObject;
                    entitiesOwnedLeft.RemoveAt(i);

                    RelocateEntity(entity, spawnPosition);
                    relocated = true;
                    break;
                }

                checkedSpawnpoints.RemoveAt(randomIndex);
            }

            if (!relocated) return;
        }
    }

    private void FallbackRelocateToPlayer(GameObject playerObject)
    {
        for (int i = entitiesOwnedLeft.Count - 1; i >= 0; i--)
        {
            GameObject entity = entitiesOwnedLeft[i].gameObject;
            entitiesOwnedLeft.RemoveAt(i);

            if (playerObject == null)
            {
                Destroy(entity);
                continue;
            }

            Vector2 offset2D = Random.insideUnitCircle * fallbackRadius;
            Vector3 fallbackPosition = playerObject.transform.position + new Vector3(offset2D.x, offset2D.y, 0f);

            RelocateEntity(entity, fallbackPosition);
        }
    }

    private void RelocateEntity(GameObject entity, Vector3 targetPosition)
    {
        if (entity.TryGetComponent(out Rigidbody2D rigidbody2D))
        {
            rigidbody2D.position = targetPosition;
            rigidbody2D.linearVelocity = Vector2.zero;
            rigidbody2D.angularVelocity = 0f;
        }

        entity.transform.position = targetPosition;
    }
}