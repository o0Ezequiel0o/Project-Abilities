using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using VContainer.Unity;

namespace Zeke.Scenes
{
    public class SceneTransitionService : MonoBehaviour, ISceneTransitionService
    {
        [SerializeField] private LifetimeScope gameScope;

        public bool IsTransitioning { get; private set; }
        private readonly HashSet<SceneHandle> claimedHandles = new();

        private void Awake()
        {
            for (int i = 0; i < SceneManager.sceneCount; i++)
            {
                claimedHandles.Add(SceneManager.GetSceneAt(i).handle);
            }

            SceneManager.sceneUnloaded += OnSceneUnloaded;
        }

        private void OnDestroy()
        {
            SceneManager.sceneUnloaded -= OnSceneUnloaded;
        }

        private void OnSceneUnloaded(Scene scene)
        {
            claimedHandles.Remove(scene.handle);
        }

        public void ExecuteTransition(
            Scene currentScene,
            SceneReference sceneToLoad,
            bool unloadCurrentScene = true,
            LifetimeScope parentScope = null)
        {
            if (IsTransitioning) return;

            SceneReference[] targets = sceneToLoad != null
                ? new[] { sceneToLoad }
                : System.Array.Empty<SceneReference>();

            _ = RunTransitionAsync(currentScene, targets, unloadCurrentScene, parentScope);
        }

        public void ExecuteTransition(
            Scene currentScene,
            IEnumerable<SceneReference> scenesToLoad,
            bool unloadCurrentScene = true,
            LifetimeScope parentScope = null)
        {
            if (IsTransitioning) return;
            _ = RunTransitionAsync(currentScene, scenesToLoad, unloadCurrentScene, parentScope);
        }

        private async Awaitable RunTransitionAsync(
            Scene currentScene,
            IEnumerable<SceneReference> scenesToLoad,
            bool unloadCurrentScene,
            LifetimeScope explicitParentScope)
        {
            IsTransitioning = true;
            Time.timeScale = 1f;

            try
            {
                // Resolve target parent scope BEFORE potentially unloading currentScene
                LifetimeScope targetParentScope = ResolveParentScope(currentScene, unloadCurrentScene, explicitParentScope);

                // 1. Run any scene-specific cleanup hooks before tearing down currentScene
                if (unloadCurrentScene && currentScene.IsValid() && currentScene.isLoaded)
                {
                    await RunSceneCleanupsAsync(currentScene);

                    // 2. Unload the scene that requested the transition
                    await SceneManager.UnloadSceneAsync(currentScene);
                }

                // 3. Load each target scene sequentially and attach its LifetimeScope under targetParentScope
                if (scenesToLoad != null)
                {
                    foreach (SceneReference sceneRef in scenesToLoad)
                    {
                        if (sceneRef != null)
                        {
                            await LoadAdditiveWithScopeAsync(sceneRef, targetParentScope);
                        }
                    }
                }
            }
            finally
            {
                IsTransitioning = false;
            }
        }

        private LifetimeScope ResolveParentScope(Scene currentScene, bool unloadCurrentScene, LifetimeScope explicitParentScope)
        {
            // 1. Use explicitly passed scope if provided
            if (explicitParentScope != null)
            {
                return explicitParentScope;
            }

            // 2. If currentScene stays loaded (e.g. GameInstance loading a Level), inherit its LifetimeScope
            if (!unloadCurrentScene && currentScene.IsValid() && currentScene.isLoaded)
            {
                LifetimeScope sceneScope = LifetimeScope.Find<LifetimeScope>(currentScene);
                if (sceneScope != null)
                {
                    return sceneScope;
                }
            }

            // 3. Fallback to the root gameScope (e.g. MainMenu unloading into GameInstance)
            return gameScope;
        }

        private static async Awaitable RunSceneCleanupsAsync(Scene scene)
        {
            GameObject[] roots = scene.GetRootGameObjects();
            for (int i = 0; i < roots.Length; i++)
            {
                ISceneCleanup[] cleanups = roots[i].GetComponentsInChildren<ISceneCleanup>(true);
                for (int j = 0; j < cleanups.Length; j++)
                {
                    await cleanups[j].CleanupBeforeUnloadAsync();
                }
            }
        }

        private async Awaitable<Scene> LoadAdditiveWithScopeAsync(SceneReference sceneRef, LifetimeScope parentScope)
        {
            await SceneManager.LoadSceneAsync(sceneRef.Name, LoadSceneMode.Additive);

            for (int i = 0; i < SceneManager.sceneCount; i++)
            {
                Scene candidate = SceneManager.GetSceneAt(i);
                if (candidate.name == sceneRef.Name && candidate.isLoaded && claimedHandles.Add(candidate.handle))
                {
                    BuildChildScope(candidate, parentScope);
                    return candidate;
                }
            }

            return default;
        }

        private static void BuildChildScope(Scene scene, LifetimeScope parentScope)
        {
            GameObject[] roots = scene.GetRootGameObjects();
            for (int i = 0; i < roots.Length; i++)
            {
                if (roots[i].TryGetComponent(out LifetimeScope childScope))
                {
                    if (parentScope != null)
                    {
                        using (LifetimeScope.EnqueueParent(parentScope))
                        {
                            childScope.Build();
                        }
                    }
                    else
                    {
                        childScope.Build();
                    }
                    break;
                }
            }
        }
    }
}
