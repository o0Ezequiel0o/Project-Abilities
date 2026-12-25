using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Zeke.Scenes.Transitions
{
    public class TransitionHandler : MonoBehaviour
    {
        private static readonly HashSet<SceneHandle> claimedSceneHandles = new HashSet<SceneHandle>();
        private readonly List<Transition> activeTransitions = new List<Transition>();

        private bool isDestroyed = false;

#if UNITY_EDITOR
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Initialize()
        {
            claimedSceneHandles.Clear();
        }
#endif

        public void ExecuteTransition(List<ISceneTransition> sceneTransitions)
        {
            Transition transition = new Transition(this, new Queue<ISceneTransition>(sceneTransitions));
            activeTransitions.Add(transition);
            transition.Execute();
        }

        public void FinishTransition(Transition transition)
        {
            activeTransitions.Remove(transition);
        }

        public AsyncOperation LoadAsync(string name, Action<AsyncResult> onFinished)
        {
            AsyncOperation op = SceneManager.LoadSceneAsync(name, LoadSceneMode.Additive);

            if (op != null)
            {
                op.completed += _ =>
                {
                    Scene matchedScene = default;

                    for (int i = 0; i < SceneManager.sceneCount; i++)
                    {
                        Scene candidate = SceneManager.GetSceneAt(i);

                        if (candidate.name == name && candidate.isLoaded && claimedSceneHandles.Add(candidate.handle))
                        {
                            matchedScene = candidate;
                            break;
                        }
                    }

                    if (isDestroyed)
                    {
                        if (matchedScene.IsValid())
                        {
                            Debug.LogWarning($"'{matchedScene.name}' was loaded after the handler was destroyed. Cleaning up scene automatically." +
                                $"Ensure that the scene is unloaded at the end of transitions.");

                            claimedSceneHandles.Remove(matchedScene.handle);
                            SceneManager.UnloadSceneAsync(matchedScene);
                        }
                        return;
                    }

                    if (!matchedScene.IsValid())
                    {
                        throw new Exception($"Invalid Scene loaded: {name}");
                    }

                    onFinished?.Invoke(new AsyncResult(matchedScene, true));
                };
            }
            else
            {
                throw new Exception($"Failed to start loading scene: {name}");
            }

            return op;
        }

        public AsyncOperation UnloadAsync(Scene scene, Action<AsyncResult> onFinished)
        {
            if (scene.IsValid() && scene.isLoaded)
            {
                AsyncOperation op = SceneManager.UnloadSceneAsync(scene);

                if (op != null)
                {
                    if (onFinished != null)
                    {
                        op.completed += _ =>
                        {
                            if (isDestroyed) return;
                            onFinished.Invoke(new AsyncResult(scene, true));
                        };
                    }
                    return op;
                }
            }

            onFinished?.Invoke(new AsyncResult(scene, false));
            return null;
        }

        private void Awake()
        {
            SceneManager.sceneUnloaded += OnSceneUnloaded;
        }

        private void OnDestroy()
        {
            isDestroyed = true;

            SceneManager.sceneUnloaded -= OnSceneUnloaded;

            CancelTransitions();
            activeTransitions.Clear();
        }

        private void CancelTransitions()
        {
            for (int i = activeTransitions.Count - 1; i >= 0; i--)
            {
                activeTransitions[i].Cancel();
            }
        }

        private void OnSceneUnloaded(Scene scene)
        {
            claimedSceneHandles.Remove(scene.handle);
        }

        public struct AsyncResult
        {
            public Scene scene;
            public bool completed;

            public AsyncResult(Scene scene, bool completed)
            {
                this.scene = scene;
                this.completed = completed;
            }
        }
    }
}