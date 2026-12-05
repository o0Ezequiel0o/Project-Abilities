using System;
using UnityEngine;
using UnityEngine.SceneManagement;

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
                sceneReference.Unload(gameObject.scene);
            }
        }

        private void Start()
        {
            if (executeIn == ExecuteIn.Start)
            {
                sceneReference.Unload(gameObject.scene);
            }
        }

        public void Unload()
        {
            sceneReference.Unload(gameObject.scene);
        }

        public void Unload(Scene scene)
        {
            sceneReference.Unload(scene);
        }

        public void Unload(Scene scene, Action onUnloaded)
        {
            sceneReference.Unload(scene, onUnloaded);
        }
    }
}