using System.Collections.Generic;
using UnityEngine.SceneManagement;
using VContainer.Unity;

namespace Zeke.Scenes
{
    public interface ISceneTransitionService
    {
        bool IsTransitioning { get; }

        public void ExecuteTransition(Scene currentScene, SceneReference sceneToLoad, bool unloadCurrentScene = true, LifetimeScope parentScope = null);

        public void ExecuteTransition(Scene currentScene, IEnumerable<SceneReference> scenesToLoad, bool unloadCurrentScene = true, LifetimeScope parentScope = null);
    }
}