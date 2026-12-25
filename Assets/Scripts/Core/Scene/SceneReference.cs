using System;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Zeke.Scenes
{
    [CreateAssetMenu(fileName = "Scene", menuName = "Scene/Scene Reference", order = 1)]
    public class SceneReference : ScriptableObject
    {
        [field: SerializeField] public string Name { get; private set; }

        private static readonly HashSet<SceneHandle> ClaimedSceneHandles = new();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Initialize()
        {
            ClaimedSceneHandles.Clear();

            for (int i = 0; i < SceneManager.sceneCount; i++)
            {
                ClaimedSceneHandles.Add(SceneManager.GetSceneAt(i).handle);
            }

            SceneManager.sceneUnloaded -= OnSceneUnloaded;
            SceneManager.sceneUnloaded += OnSceneUnloaded;
        }

        private static void OnSceneUnloaded(Scene scene)
        {
            ClaimedSceneHandles.Remove(scene.handle);
        }

        public void Load(LoadSceneMode loadSceneMode)
        {
            if (loadSceneMode == LoadSceneMode.Single)
            {
                ClaimedSceneHandles.Clear();
            }

            SceneManager.LoadScene(Name, loadSceneMode);
        }

        public void LoadAsyncEvent(LoadSceneMode loadSceneMode)
        {
            LoadAsync(loadSceneMode, null);
        }

        public AsyncOperation LoadAsync(LoadSceneMode loadSceneMode, Action<Scene> onLoaded)
        {
            return loadSceneMode switch
            {
                LoadSceneMode.Single => LoadAsyncInternal(LoadSceneMode.Single, onLoaded),
                LoadSceneMode.Additive => LoadAsyncInternal(LoadSceneMode.Additive, onLoaded),
                _ => throw new NotImplementedException($"{loadSceneMode} not implemented for scene loading"),
            };
        }

        public void Unload()
        {
            SceneManager.UnloadSceneAsync(Name);
        }

        public void Unload(Action onUnloaded)
        {
            Scene scene = SceneManager.GetSceneByName(Name);

            if (scene.IsValid() && scene.isLoaded)
            {
                AsyncOperation op = SceneManager.UnloadSceneAsync(scene);

                if (op != null && onUnloaded != null)
                {
                    op.completed += _ => onUnloaded.Invoke();
                }
            }
            else
            {
                onUnloaded?.Invoke();
            }
        }

        public AsyncOperation Unload(Scene scene, Action onUnloaded = null)
        {
            if (scene.IsValid() && scene.isLoaded)
            {
                AsyncOperation op = SceneManager.UnloadSceneAsync(scene);

                if (op != null && onUnloaded != null)
                {
                    op.completed += _ => onUnloaded.Invoke();
                }
                return op;
            }

            onUnloaded?.Invoke();

            return null;
        }

        private void OnValidate()
        {
            if (string.IsNullOrWhiteSpace(Name))
            {
                Name = name;
            }
        }

        private AsyncOperation LoadAsyncInternal(LoadSceneMode mode, Action<Scene> onLoaded)
        {
            AsyncOperation op = SceneManager.LoadSceneAsync(Name, mode);

            if (op != null)
            {
                op.completed += _ =>
                {
                    if (mode == LoadSceneMode.Single)
                    {
                        ClaimedSceneHandles.Clear();
                    }

                    Scene matchedScene = default;

                    for (int i = 0; i < SceneManager.sceneCount; i++)
                    {
                        Scene candidate = SceneManager.GetSceneAt(i);
                        if (candidate.name == Name && candidate.isLoaded && ClaimedSceneHandles.Add(candidate.handle))
                        {
                            matchedScene = candidate;
                            break;
                        }
                    }

                    if (matchedScene.IsValid())
                    {
                        onLoaded?.Invoke(matchedScene);
                    }
                };
            }

            return op;
        }
    }
}