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
            switch (loadSceneMode)
            {
                case LoadSceneMode.Single:
                    LoadSingle();
                    break;

                case LoadSceneMode.Additive:
                    LoadAdditive();
                    break;

                default:
                    throw new System.NotImplementedException($"{loadSceneMode} not implemented for scene loading");
            }
        }

        public void Unload()
        {
            Scene scene = SceneManager.GetSceneByName(Name);

            if (scene.isLoaded)
            {
                SceneManager.UnloadSceneAsync(Name);
            }
        }

        private void LoadSingle()
        {
            SceneManager.LoadScene(Name);
        }

        private void LoadAdditive()
        {
            Scene scene = SceneManager.GetSceneByName(Name);

            if (!scene.isLoaded)
            {
                SceneManager.LoadSceneAsync(Name, LoadSceneMode.Additive);
            }

            //Scene scene = SceneManager.GetSceneByName(Name);

            //if (!scene.isLoaded)
            //{
            //    AsyncOperation loadOp = SceneManager.LoadSceneAsync(Name, LoadSceneMode.Additive);

            //    if (loadOp != null)
            //    {
            //        loadOp.completed += _ =>
            //        {
            //            Scene loadedScene = SceneManager.GetSceneByName(Name);
            //            if (loadedScene.IsValid())
            //            {
            //                SceneManager.SetActiveScene(loadedScene);
            //            }
            //        };
            //    }
            //}
        }

        private void OnValidate()
        {
            if (string.IsNullOrWhiteSpace(Name))
                Name = name;
        }
    }
}