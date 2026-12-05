using UnityEngine;
using UnityEngine.SceneManagement;
using VContainer.Unity;

namespace Zeke.Scenes
{
    public class LoadSceneOnScope : MonoBehaviour
    {
        [SerializeField] private ParentMode parentMode = ParentMode.UseAssignedScope;

        [SerializeField] private LifetimeScope scope;
        [SerializeField] private ExecuteIn executeIn;

        [Space]

        [SerializeField] private SceneReference sceneReference;
        [SerializeField] private LoadSceneMode loadSceneMode;

        private void Awake()
        {
            if (executeIn == ExecuteIn.Awake)
            {
                LoadAsync();
            }
        }

        private void Start()
        {
            if (executeIn == ExecuteIn.Start)
            {
                LoadAsync();
            }
        }

        public void LoadAsyncEvent()
        {
            LoadAsync();
        }

        public AsyncOperation LoadAsync()
        {
            if (scope == null)
            {
                Debug.LogWarning($"[{nameof(LoadSceneOnScope)}] Assigned scope is null on {name}.", this);
                return null;
            }

            LifetimeScope targetParent = parentMode == ParentMode.UseParentOfAssignedScope
                ? scope.Parent
                : scope;

            return sceneReference.LoadAsync(loadSceneMode, scene => BuildChildScope(scene, targetParent));
        }

        private static void BuildChildScope(Scene scene, LifetimeScope parentScope)
        {
            if (parentScope == null)
            {
                Debug.LogWarning($"Building scope for {scene} failed, scope is null. Make sure it was not destroyed.");
                return;
            }

            GameObject[] roots = scene.GetRootGameObjects();

            for (int i = 0; i < roots.Length; i++)
            {
                if (roots[i].TryGetComponent(out LifetimeScope childScope))
                {
                    using (LifetimeScope.EnqueueParent(parentScope))
                    {
                        childScope.Build();
                    }
                    break;
                }
            }
        }

        private enum ParentMode
        {
            UseAssignedScope,
            UseParentOfAssignedScope
        }
    }
}