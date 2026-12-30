using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using VContainer;
using VContainer.Unity;
using Zeke.Entities;
using Zeke.Scenes.Transitions;

public class RunLevelHandler : MonoBehaviour
{
    [Header("Dependency")]
    [SerializeField] private RunDifficultyHandler runDifficultyHandler;

    [Header("Minions")]
    [SerializeField] private float fallbackRelocateRadius = 1.5f;

    public int CurrentLevel { get; private set; }
    public GameLevel CurrentGameLevel { get; private set; }
    public GameLevelInstance CurrentLevelInstance { get; private set; }

    public bool IsTransitioning { get; private set; }

    public event Action<LevelUnloadEvent> OnUnloadLevel;
    public event Action<LevelUnloadedEvent> OnUnloadedLevel;

    public event Action<LevelLoadEvent> OnLoadLevel;
    public event Action<LevelLoadedEvent> OnLoadedLevel;

    public event Action<LevelEndEvent> OnLevelEnd;
    public event Action<LevelStartEvent> OnLevelStart;

    private LevelRegistry levelRegistry;
    private IPlayerProvider playerProvider;
    private GameInstanceTransitionHandler gameInstanceTransitionHandler;

    private MapGenerator subscribedMapGenerator;

    private readonly List<Spawnpoint> checkedSpawnpoints = new List<Spawnpoint>(8);
    private readonly List<EntityOwnership> entitiesOwnedLeft = new List<EntityOwnership>(64);

    [Inject]
    public void Construct(LevelRegistry levelRegistry, IPlayerProvider playerProvider, GameInstanceTransitionHandler gameInstanceTransitionHandler)
    {
        this.levelRegistry = levelRegistry;
        this.playerProvider = playerProvider;
        this.gameInstanceTransitionHandler = gameInstanceTransitionHandler;
    }

    private void Start()
    {
        LoadLevel(levelRegistry.GetRandomStartLevel());
    }

    public void LoadNextLevel()
    {
        if (IsTransitioning || CurrentGameLevel == null) return;

        string nextLevelID = CurrentGameLevel.GetNextLevel();
        LoadNewLevel(nextLevelID, onCompleted: () =>
        {
            CurrentLevel += 1;
            runDifficultyHandler.ApplyStageDifficultyJump();
        });
    }

    public void LoadNewLevel(GameLevel level)
    {
        if (level == null) return;
        LoadNewLevel(level.ID);
    }

    public void UnloadLevel(Action onUnloaded = null)
    {
        if (IsTransitioning || CurrentLevelInstance == null) return;

        IsTransitioning = true;
        TransitionHandler handler = gameInstanceTransitionHandler.Handler;

        List<ISceneTransition> steps = new List<ISceneTransition>
        {
            CreateUnloadStep(handler, CurrentLevelInstance, () =>
            {
                IsTransitioning = false;
                onUnloaded?.Invoke();
            })
        };

        handler.ExecuteTransition(steps);
    }

    public void UnloadCurrentLevelForExit(Action onUnloaded = null)
    {
        UnloadLevel(onUnloaded);
    }

    public void EndLevel()
    {
        OnLevelEnd?.Invoke(new LevelEndEvent());
    }

    private void OnDisable()
    {
        UnsubscribeFromMapGenerator();
    }

    private void LoadNewLevel(string levelID, Action onCompleted = null)
    {
        if (IsTransitioning) return;

        GameLevel nextLevel = levelRegistry.GetLevel(levelID);
        if (nextLevel == null) return;

        IsTransitioning = true;
        TransitionHandler handler = gameInstanceTransitionHandler.Handler;
        var steps = new List<ISceneTransition>();

        if (CurrentLevelInstance != null)
        {
            steps.Add(CreateUnloadStep(handler, CurrentLevelInstance));
        }

        steps.Add(CreateLoadStep(handler, nextLevel, () =>
        {
            IsTransitioning = false;
            onCompleted?.Invoke();
        }));

        handler.ExecuteTransition(steps);
    }

    private void LoadLevel(GameLevel level)
    {
        if (IsTransitioning || level == null) return;

        IsTransitioning = true;
        TransitionHandler handler = gameInstanceTransitionHandler.Handler;

        var steps = new List<ISceneTransition>
        {
            CreateLoadStep(handler, level, () => IsTransitioning = false)
        };

        handler.ExecuteTransition(steps);
    }

    private ISceneTransition CreateUnloadStep(TransitionHandler handler, GameLevelInstance levelInstance, Action onStepFinished = null)
    {
        OnUnloadLevel?.Invoke(new LevelUnloadEvent(levelInstance));
        UnsubscribeFromMapGenerator();

        return new UnloadScene(handler, levelInstance.gameObject.scene, _ =>
        {
            CurrentGameLevel = null;
            CurrentLevelInstance = null;

            OnUnloadedLevel?.Invoke(new LevelUnloadedEvent(levelInstance));
            onStepFinished?.Invoke();
        });
    }

    private ISceneTransition CreateLoadStep(TransitionHandler handler, GameLevel level, Action onStepFinished = null)
    {
        OnLoadLevel?.Invoke(new LevelLoadEvent(level));

        return new LoadScene(handler, level.Scene.Name, result =>
        {
            OnLevelLoaded(result, level);
            onStepFinished?.Invoke();
        });
    }

    private void OnLevelLoaded(TransitionHandler.AsyncResult result, GameLevel level)
    {
        if (this == null || !result.completed || !result.scene.IsValid() || !result.scene.isLoaded) return;

        Scene scene = result.scene;
        GameObject[] rootGameObjects = scene.GetRootGameObjects();

        CurrentLevelInstance = null;
        LifetimeScope childScope = null;

        for (int i = 0; i < rootGameObjects.Length; i++)
        {
            if (CurrentLevelInstance == null)
            {
                CurrentLevelInstance = rootGameObjects[i].GetComponentInChildren<GameLevelInstance>();
            }

            if (childScope == null)
            {
                rootGameObjects[i].TryGetComponent(out childScope);
            }

            if (childScope != null && CurrentLevelInstance != null)
            {
                break;
            }
        }

        if (CurrentLevelInstance == null)
        {
            throw new Exception($"'{scene.name}' is loaded as a level, but does not implement '{nameof(GameLevelInstance)}'.");
        }
        if (childScope == null)
        {
            throw new Exception($"'{scene.name}' does not implement {nameof(LifetimeScope)}");
        }

        gameInstanceTransitionHandler.BuildChildScope(result);

        CurrentGameLevel = level;

        OnLoadedLevel?.Invoke(new LevelLoadedEvent(CurrentLevelInstance, CurrentGameLevel));
        OnLevelStart?.Invoke(new LevelStartEvent());

        HandleLevelMinions();
    }

    private void HandleLevelMinions()
    {
        FilterAndDestroyNonAllyMinions();

        if (entitiesOwnedLeft.Count == 0 || CurrentLevelInstance == null) return;

        MapGenerator mapGenerator = CurrentLevelInstance.MapGenerator;

        if (mapGenerator == null || mapGenerator.LootGenerated)
        {
            ProcessRemainingMinions();
        }
        else
        {
            subscribedMapGenerator = mapGenerator;
            subscribedMapGenerator.OnLootGenerated += OnLootGenerated;
        }
    }

    private void FilterAndDestroyNonAllyMinions()
    {
        entitiesOwnedLeft.Clear();
        entitiesOwnedLeft.AddRange(FindObjectsByType<EntityOwnership>(FindObjectsInactive.Exclude));

        LocalPlayer localPlayer = playerProvider.LocalPlayer;
        GameObject playerObject = localPlayer == null ? null : localPlayer.gameObject;
        EntityOwnership playerOwnership = null;

        if (playerObject != null)
        {
            playerObject.TryGetComponent(out playerOwnership);
        }

        for (int i = entitiesOwnedLeft.Count - 1; i >= 0; i--)
        {
            EntityOwnership ownership = entitiesOwnedLeft[i];

            if (ownership == null)
            {
                entitiesOwnedLeft.RemoveAt(i);
                continue;
            }

            GameObject ownedEntity = ownership.gameObject;

            if (playerObject != null && ownedEntity == playerObject)
            {
                entitiesOwnedLeft.RemoveAt(i);
                continue;
            }

            bool isPlayerMinion = playerOwnership != null && ownership.HasOwner(playerOwnership);

            if (!isPlayerMinion || !ownedEntity.TryGetComponent(out EntityTypeIdentifier entityType) || entityType.Type != EntityType.Minion)
            {
                Destroy(ownedEntity);
                entitiesOwnedLeft.RemoveAt(i);
            }
        }
    }

    private void ProcessRemainingMinions()
    {
        GameObject playerObject = playerProvider.LocalPlayer == null 
            ? null : playerProvider.LocalPlayer.gameObject;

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

        IReadOnlyList<Spawnpoint> spawnpoints = CurrentLevelInstance.Spawnpoints;
        checkedSpawnpoints.Clear();

        if (spawnpoints != null && spawnpoints.Count > 0)
        {
            checkedSpawnpoints.AddRange(spawnpoints);
            ProcessRelocation();
        }
        else
        {
            Debug.LogWarning($"Can't relocate ally minions, no spawnpoints detected in level '{CurrentGameLevel.name}'. Falling back to player position.");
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
                int randomIndex = UnityEngine.Random.Range(0, checkedSpawnpoints.Count);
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

            Vector2 offset2D = UnityEngine.Random.insideUnitCircle * fallbackRelocateRadius;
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

    private void OnLootGenerated()
    {
        UnsubscribeFromMapGenerator();

        if (CurrentLevelInstance != null)
        {
            ProcessRemainingMinions();
        }
    }

    private void UnsubscribeFromMapGenerator()
    {
        if (subscribedMapGenerator != null)
        {
            subscribedMapGenerator.OnLootGenerated -= OnLootGenerated;
            subscribedMapGenerator = null;
        }
    }

    public readonly struct LevelEndEvent { }

    public readonly struct LevelStartEvent { }

    public struct LevelLoadEvent
    {
        public GameLevel GameLevel { get; private set; }

        public LevelLoadEvent(GameLevel gameLevel)
        {
            GameLevel = gameLevel;
        }
    }

    public readonly struct LevelLoadedEvent
    {
        public readonly GameLevelInstance levelInstance;
        public readonly GameLevel gameLevel;

        public LevelLoadedEvent(GameLevelInstance levelInstance, GameLevel gameLevel)
        {
            this.levelInstance = levelInstance;
            this.gameLevel = gameLevel;
        }
    }

    public readonly struct LevelUnloadEvent
    {
        public readonly GameLevelInstance levelInstance;

        public LevelUnloadEvent(GameLevelInstance levelInstance)
        {
            this.levelInstance = levelInstance;
        }
    }

    public readonly struct LevelUnloadedEvent
    {
        public readonly GameLevelInstance levelInstance;

        public LevelUnloadedEvent(GameLevelInstance levelInstance)
        {
            this.levelInstance = levelInstance;
        }
    }
}