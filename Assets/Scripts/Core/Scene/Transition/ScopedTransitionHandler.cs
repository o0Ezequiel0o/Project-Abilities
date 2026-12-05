using UnityEngine;
using VContainer.Unity;
using Zeke.Scenes.Transitions;

public abstract class ScopedTransitionHandler
{
    public TransitionHandler Handler { get; }
    private readonly LifetimeScope scope;

    protected ScopedTransitionHandler(TransitionHandler handler, LifetimeScope scope)
    {
        Handler = handler;
        this.scope = scope;
    }

    public void BuildChildScope(TransitionHandler.AsyncResult result)
    {
        if (!result.completed || !result.scene.IsValid()) return;

        if (scope == null)
        {
            return;
        }

        foreach (GameObject root in result.scene.GetRootGameObjects())
        {
            if (root.TryGetComponent(out LifetimeScope childScope))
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