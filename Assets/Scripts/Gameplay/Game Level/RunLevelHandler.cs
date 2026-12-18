using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using VContainer;
using VContainer.Unity;
using Zeke.Scenes.Transitions;

public class RunLevelHandler : MonoBehaviour
{
    [SerializeField] private GameDifficulty difficulty;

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

    private Run run;
    private LevelRegistry levelRegistry;
    private GameInstanceTransitionHandler gameInstanceTransitionHandler;

    [Inject]
    public void Construct(Run run, LevelRegistry levelRegistry, GameInstanceTransitionHandler gameInstanceTransitionHandler)
    {
        this.run = run;
        this.levelRegistry = levelRegistry;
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
            UpdateDifficulty();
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

    private void UpdateDifficulty()
    {
        run.Difficulty += difficulty.DifficultyPerLevel * CurrentLevel;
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