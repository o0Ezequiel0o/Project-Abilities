using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Zeke.Scenes
{
    [CreateAssetMenu(fileName = "Scene", menuName = "Scene Reference", order = 1)]
    public class SceneReference : ScriptableObject
    {
        [field: SerializeField] public string Name { get; private set; }

        public void Load(LoadSceneMode loadSceneMode)
        {
            SceneManager.LoadScene(Name, loadSceneMode);
        }

        public void LoadAsync(LoadSceneMode loadSceneMode, Action<Scene> onLoaded)
        {
            switch (loadSceneMode)
            {
                case LoadSceneMode.Single:
                    LoadSingle(onLoaded);
                    break;

                case LoadSceneMode.Additive:
                    LoadAdditive(onLoaded);
                    break;

                default:
                    throw new NotImplementedException($"{loadSceneMode} not implemented for scene loading");
            }
        }

        private void LoadSingle(Action<Scene> onLoaded)
        {
            AsyncOperation op = SceneManager.LoadSceneAsync(Name, LoadSceneMode.Single);
            if (op != null && onLoaded != null)
            {
                op.completed += _ => onLoaded.Invoke(SceneManager.GetSceneByName(Name));
            }
        }

        private void LoadAdditive(Action<Scene> onLoaded)
        {
            Scene scene = SceneManager.GetSceneByName(Name);

            if (!scene.isLoaded)
            {
                AsyncOperation op = SceneManager.LoadSceneAsync(Name, LoadSceneMode.Additive);
                if (op != null && onLoaded != null)
                {
                    op.completed += _ => onLoaded.Invoke(SceneManager.GetSceneByName(Name));
                }
            }
            else
            {
                onLoaded?.Invoke(scene);
            }
        }

        public void Unload()
        {
            SceneManager.UnloadSceneAsync(Name);
        }

        public void Unload(Action onUnloaded)
        {
            Scene scene = SceneManager.GetSceneByName(Name);

            if (scene.isLoaded)
            {
                AsyncOperation op = SceneManager.UnloadSceneAsync(Name);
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

        private void OnValidate()
        {
            if (string.IsNullOrWhiteSpace(Name))
            {
                Name = name;
            }
        }
    }
}