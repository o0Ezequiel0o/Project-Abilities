using System.Collections.Generic;
using UnityEngine;
using VContainer.Unity;
using Zeke.Scenes;
using Zeke.Scenes.Transitions;

public class LoadSceneTransition : MonoBehaviour
{
    [SerializeField] private LifetimeScope scope;
    [SerializeField] private TransitionHandler handler;

    [Space]

    [SerializeField] private SceneReference sceneReference;
    [SerializeField] private bool loadOnStart = false;

    private void Start()
    {
        if (loadOnStart)
        {
            Execute();
        }
    }

    public void Execute()
    {
        List<ISceneTransition> transitions = new List<ISceneTransition>
        {
            new LoadScene(handler, sceneReference.Name, BuildChildScope)
        };

        handler.ExecuteTransition(transitions);
    }

    private void BuildChildScope(TransitionHandler.AsyncResult result)
    {
        if (!result.completed || !result.scene.IsValid()) return;

        if (scope == null)
        {
            Debug.LogWarning($"Building scope for '{result.scene.name}' failed: parent scope is null.");
            return;
        }

        GameObject[] roots = result.scene.GetRootGameObjects();

        for (int i = 0; i < roots.Length; i++)
        {
            if (roots[i].TryGetComponent(out LifetimeScope childScope))
            {
                using (LifetimeScope.EnqueueParent(scope))
                {
                    childScope.Build();
                }
                break;
            }
        }
    }
}