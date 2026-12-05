using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using VContainer;
using VContainer.Unity;

public class RunLevelHandler : MonoBehaviour
{
    [SerializeField] private LifetimeScope scope;
    [SerializeField] private GameDifficulty difficulty;

    public int CurrentLevel { get; private set; }
    public Scene CurrentLevelScene { get; private set; }
    public GameLevel CurrentGameLevel { get; private set; }
    public GameLevelInstance CurrentLevelInstance { get; private set; }

    public event Action<LevelUnloadEvent> OnUnloadLevel;
    public event Action<LevelUnloadedEvent> OnUnloadedLevel;

    public event Action<LevelLoadEvent> OnLoadLevel;
    public event Action<LevelLoadedEvent> OnLoadedLevel;

    public event Action<LevelEndEvent> OnLevelEnd;
    public event Action<LevelStartEvent> OnLevelStart;

    public bool HasActiveLevel => CurrentLevelScene.IsValid() && CurrentLevelScene.isLoaded;

    private AsyncOperation currentLoadOp;
    private Action pendingExitCallback;

    private Run run;
    private LevelRegistry levelRegistry;

    private bool isLoadingLevel = false;
    private bool isExitingRun = false;

    [Inject]
    public void Construct(Run run, LevelRegistry levelRegistry)
    {
        this.run = run;
        this.levelRegistry = levelRegistry;
    }

    private void Start()
    {
        LoadLevel(levelRegistry.GetRandomStartLevel());
    }

    private void OnDestroy()
    {
        isExitingRun = true;
    }

    public bool LoadNextLevel()
    {
        if (this == null || isExitingRun || CurrentGameLevel == null) return false;

        if (!LoadNewLevel(CurrentGameLevel.GetNextLevel()))
        {
            return false;
        }

        CurrentLevel += 1;
        UpdateDifficulty();

        return true;
    }

    public bool LoadNewLevel(GameLevel level)
    {
        return level != null && LoadNewLevel(level.ID);
    }

    public void EndLevel()
    {
        if (this == null || isExitingRun) return;

        OnLevelEnd?.Invoke(new LevelEndEvent());
    }

    public void UnloadLevel()
    {
        if (CurrentLevelInstance != null)
        {
            UnloadLevel(CurrentLevelInstance);
        }
    }

    public void UnloadLevel(Action onUnloaded)
    {
        if (CurrentLevelInstance != null)
        {
            UnloadLevel(CurrentLevelInstance, onUnloaded);
        }
        else
        {
            onUnloaded?.Invoke();
        }
    }

    public void UnloadCurrentLevelForExit(Action onUnloaded)
    {
        isExitingRun = true;

        if (currentLoadOp != null && !currentLoadOp.isDone)
        {
            pendingExitCallback = onUnloaded;
            return;
        }

        if (HasActiveLevel)
        {
            if (CurrentLevelInstance != null && CurrentGameLevel != null)
            {
                UnloadLevel(CurrentLevelInstance, onUnloaded);
            }
            else
            {
                Scene sceneToUnload = CurrentLevelScene;
                CurrentLevelScene = default;
                SceneManager.UnloadSceneAsync(sceneToUnload).completed += _ => onUnloaded?.Invoke();
            }
            return;
        }

        onUnloaded?.Invoke();
    }

    private void UpdateDifficulty()
    {
        run.Difficulty += difficulty.DifficultyPerLevel * CurrentLevel;
    }

    private bool LoadNewLevel(string levelID)
    {
        if (this == null || isExitingRun || isLoadingLevel)
        {
            return false;
        }

        GameLevel nextLevel = levelRegistry.GetLevel(levelID);
        if (nextLevel == null) return false;

        isLoadingLevel = true;

        if (CurrentLevelInstance != null || HasActiveLevel)
        {
            UnloadLevel(CurrentLevelInstance, () =>
            {
                if (this == null || isExitingRun)
                {
                    isLoadingLevel = false;
                    return;
                }

                LoadLevel(nextLevel);
            });
        }
        else
        {
            LoadLevel(nextLevel);
        }

        return true;
    }

    private void UnloadLevel(GameLevelInstance levelInstance)
    {
        UnloadLevel(levelInstance, null);
    }

    private void UnloadLevel(GameLevelInstance levelInstance, Action onUnloaded)
    {
        OnUnloadLevel?.Invoke(new LevelUnloadEvent(levelInstance));

        if (levelInstance == null && !HasActiveLevel)
        {
            onUnloaded?.Invoke();
            return;
        }

        Scene sceneToUnload = CurrentLevelScene.IsValid() ? CurrentLevelScene : levelInstance.Scene;
        GameLevel previousGameLevel = CurrentGameLevel;

        CurrentLevelScene = default;
        CurrentGameLevel = null;
        CurrentLevelInstance = null;

        void HandleUnloaded()
        {
            OnUnloadedLevel?.Invoke(new LevelUnloadedEvent(levelInstance));
            onUnloaded?.Invoke();
        }

        if (previousGameLevel != null)
        {
            previousGameLevel.Scene.Unload(sceneToUnload, HandleUnloaded);
        }
        else if (sceneToUnload.IsValid() && sceneToUnload.isLoaded)
        {
            SceneManager.UnloadSceneAsync(sceneToUnload).completed += _ => HandleUnloaded();
        }
        else
        {
            HandleUnloaded();
        }
    }

    private void LoadLevel(GameLevel level)
    {
        if (this == null || isExitingRun)
        {
            isLoadingLevel = false;
            return;
        }

        isLoadingLevel = true;
        OnLoadLevel?.Invoke(new LevelLoadEvent(level));
        currentLoadOp = level.Scene.LoadAsync(LoadSceneMode.Additive, (scene) => OnLevelLoaded(scene, level));
    }

    private void OnLevelLoaded(Scene scene, GameLevel level)
    {
        currentLoadOp = null;
        isLoadingLevel = false;

        if (this == null)
        {
            if (scene.IsValid() && scene.isLoaded)
            {
                level.Scene.Unload(scene, null);
            }
            return;
        }

        if (!scene.IsValid() || !scene.isLoaded)
        {
            if (isExitingRun)
            {
                pendingExitCallback?.Invoke();
                pendingExitCallback = null;
            }
            return;
        }

        if (isExitingRun)
        {
            level.Scene.Unload(scene, () =>
            {
                pendingExitCallback?.Invoke();
                pendingExitCallback = null;
            });
            return;
        }

        CurrentLevelScene = scene;
        CurrentLevelInstance = null;

        GameObject[] rootGameObjects = scene.GetRootGameObjects();

        bool hasChildScope = false;

        bool FinishedBuildingLevel() => hasChildScope && CurrentLevelInstance != null;

        for (int i = 0; i < rootGameObjects.Length; i++)
        {
            if (CurrentLevelInstance == null)
            {
                CurrentLevelInstance = rootGameObjects[i].GetComponentInChildren<GameLevelInstance>();
            }

            if (!hasChildScope && rootGameObjects[i].TryGetComponent(out LifetimeScope childScope))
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
            throw new Exception($"'{scene.name}' is loaded as a level, but does not implement '{nameof(GameLevelInstance)}'.");
        }
        if (!hasChildScope)
        {
            throw new Exception($"'{scene.name}' does not implement {nameof(LifetimeScope)}");
        }

        CurrentGameLevel = level;

        OnLoadedLevel?.Invoke(new LevelLoadedEvent(CurrentLevelInstance, CurrentGameLevel));
        OnLevelStart?.Invoke(new LevelStartEvent());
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
