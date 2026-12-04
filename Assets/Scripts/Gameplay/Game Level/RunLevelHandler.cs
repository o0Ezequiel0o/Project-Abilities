using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using VContainer;
using VContainer.Unity;
using Zeke.EventSystem;

public class RunLevelHandler : MonoBehaviour
{
    [SerializeField] private LifetimeScope scope;

    public GameLevel CurrentLevel { get; private set; }
    public GameLevelInstance CurrentLevelInstance { get; private set; }

    private readonly List<GameObject> entitiesInLevel = new List<GameObject>(1024);
    private readonly List<GameObject> entitiesInLevelCopy = new List<GameObject>(1024);

    private LevelRegistry levelRegistry;

    [Inject]
    public void Construct(LevelRegistry levelRegistry)
    {
        this.levelRegistry = levelRegistry;
    }

    public void LoadNextLevel()
    {
        LoadNewLevel(CurrentLevel.GetNextLevel());
    }

    public void LoadNewLevel(GameLevel level)
    {
        LoadNewLevel(level.ID);
    }

    private void Awake()
    {
        GlobalEventBus.Subscribe<SpawnableSpawnedEvent>(OnSpawnableSpawned);
        GlobalEventBus.Subscribe<SpawnableDestroyEvent>(OnSpawnableDestroyed);
    }

    private void Start()
    {
        LoadLevel(levelRegistry.GetRandomStartLevel());
    }

    private void OnDestroy()
    {
        if (CurrentLevelInstance != null)
        {
            UnloadLevel(CurrentLevelInstance);
        }
    }

    private void LoadNewLevel(string levelID)
    {
        UnloadLevel(CurrentLevelInstance);
        LoadLevel(levelRegistry.GetLevel(levelID));
    }

    private void UnloadLevel(GameLevelInstance level)
    {
        if (level == null) return;

        DestroyNonPlayerSpawnables();
        CurrentLevel.Scene.Unload();

        CurrentLevel = null;
        CurrentLevelInstance = null;

        GlobalEventBus.Invoke(new LevelUnloadedEvent(level));
    }

    private void LoadLevel(GameLevel level)
    {
        GlobalEventBus.Invoke(new LevelLoadEvent(level));
        level.Scene.LoadAsync(LoadSceneMode.Additive, (scene) => OnLevelLoaded(scene, level));
    }

    private void OnLevelLoaded(Scene scene, GameLevel level)
    {
        if (this == null || !scene.IsValid() || !scene.isLoaded) return;

        GameObject[] rootGameObjects = scene.GetRootGameObjects();

        bool hasChildScope = false;

        bool FinishedBuildingLevel() => hasChildScope && CurrentLevelInstance != null;

        for (int i = 0; i < rootGameObjects.Length; i++)
        {
            if (CurrentLevelInstance == null)
            {
                CurrentLevelInstance = rootGameObjects[i].GetComponentInChildren<GameLevelInstance>();
            }

            if (rootGameObjects[i].TryGetComponent(out LifetimeScope childScope))
            {
                hasChildScope = true;

                using (LifetimeScope.EnqueueParent(scope))
                {
                    childScope.Build();
                }
            }

            if (FinishedBuildingLevel())
            {
                break;
            }
        }

        if (CurrentLevelInstance == null)
        {
            throw new System.Exception($"'{scene.name}' is loaded as a level, but does not implement '{nameof(GameLevelInstance)}'.");
        }
        if (!hasChildScope)
        {
            throw new System.Exception($"'{scene.name}' does not implement {nameof(LifetimeScope)}");
        }

        CurrentLevel = level;

        GlobalEventBus.Invoke(new LevelLoadedEvent(CurrentLevelInstance, CurrentLevel));
        GlobalEventBus.Invoke(new LevelStartEvent());
    }

    private static void BuildChildScope(Scene scene, LifetimeScope parentScope)
    {
        if (parentScope == null) return;

        GameObject[] roots = scene.GetRootGameObjects();

        for (int i = 0; i < roots.Length; i++)
        {
            if (roots[i].TryGetComponent(out LifetimeScope childScope))
            {
                using (LifetimeScope.EnqueueParent(parentScope))
                {
                    childScope.Build();
                }
                break;
            }
        }
    }

    private void DestroyNonPlayerSpawnables()
    {
        entitiesInLevelCopy.AddRange(entitiesInLevel);

        for (int i = 0; i < entitiesInLevelCopy.Count; i++)
        {
            if (!entitiesInLevelCopy[i].TryGetComponent(out LocalPlayer _))
            {
                Destroy(entitiesInLevelCopy[i]);
            }  
        }

        entitiesInLevelCopy.Clear();
    }

    private void OnSpawnableSpawned(SpawnableSpawnedEvent @event)
    {
        entitiesInLevel.Add(@event.spawnable);
    }

    private void OnSpawnableDestroyed(SpawnableDestroyEvent @event)
    {
        entitiesInLevel.Remove(@event.spawnable);
    }

    public readonly struct LevelEndEvent : IGlobalEvent { }

    public readonly struct LevelStartEvent : IGlobalEvent { }

    public struct LevelLoadEvent : IGlobalEvent
    {
        public GameLevel Level { get; private set; }

        public LevelLoadEvent(GameLevel level)
        {
            Level = level;
        }
    }

    public readonly struct LevelLoadedEvent : IGlobalEvent
    {
        public readonly GameLevelInstance levelInstance;
        public readonly GameLevel gameLevel;

        public LevelLoadedEvent(GameLevelInstance levelInstance, GameLevel gameLevel)
        {
            this.levelInstance = levelInstance;
            this.gameLevel = gameLevel;
        }
    }

    public readonly struct LevelUnloadedEvent : IGlobalEvent
    {
        public readonly GameLevelInstance level;

        public LevelUnloadedEvent(GameLevelInstance level)
        {
            this.level = level;
        }
    }
}