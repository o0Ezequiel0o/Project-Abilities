using UnityEngine;
using VContainer;

namespace Zeke.Scenes
{
    public class ReturnToMainMenu : MonoBehaviour
    {
        [SerializeField] private LoadSceneOnScope loadMenuScene;
        [SerializeField] private UnloadScene unloadCurrentScene;

        private RunLevelHandler runLevelHandler;
        private bool isTransitioning;

        [Inject]
        public void Construct(RunLevelHandler runLevelHandler)
        {
            this.runLevelHandler = runLevelHandler;
        }

        public void Execute()
        {
            if (isTransitioning) return;

            isTransitioning = true;

            if (runLevelHandler != null)
            {
                runLevelHandler.UnloadCurrentLevelForExit(OnLevelUnloaded);
            }
            else
            {
                OnLevelUnloaded();
            }
        }

        private void OnLevelUnloaded()
        {
            unloadCurrentScene.Unload(gameObject.scene, OnCurrentSceneUnloaded);
        }

        private void OnCurrentSceneUnloaded()
        {
            loadMenuScene.LoadAsync();
        }
    }
}