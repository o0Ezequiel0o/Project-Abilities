using UnityEngine;

namespace Zeke.Scenes
{
    public class UnloadScene : MonoBehaviour
    {
        [SerializeField] private ExecuteIn executeIn;
        [SerializeField] private SceneReference sceneReference;

        private void Awake()
        {
            if (executeIn == ExecuteIn.Awake)
            {
                sceneReference.Unload();
            }
        }

        private void Start()
        {
            if (executeIn == ExecuteIn.Start)
            {
                sceneReference.Unload();
            }
        }

        public void Unload()
        {
            sceneReference.Unload();
        }
    }
}