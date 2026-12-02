using UnityEngine;
using UnityEngine.SceneManagement;

namespace Zeke.Scenes
{
    public class LoadScene : MonoBehaviour
    {
        [SerializeField] private ExecuteIn executeIn;

        [Space]

        [SerializeField] private SceneReference sceneReference;
        [SerializeField] private LoadSceneMode loadSceneMode;

        private void Awake()
        {
            if (executeIn == ExecuteIn.Awake)
            {
                sceneReference.Load(loadSceneMode);
            }
        }

        private void Start()
        {
            if (executeIn == ExecuteIn.Start)
            {
                sceneReference.Load(loadSceneMode);
            }
        }

        public void Load()
        {
            if (executeIn == ExecuteIn.Event)
            {
                sceneReference.Load(loadSceneMode);
            }     
        }
    }
}