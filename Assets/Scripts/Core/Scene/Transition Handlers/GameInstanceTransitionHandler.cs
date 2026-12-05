using VContainer.Unity;
using Zeke.Scenes.Transitions;

public sealed class GameInstanceTransitionHandler : ScopedTransitionHandler
{
    public GameInstanceTransitionHandler(TransitionHandler handler, LifetimeScope scope) : base(handler, scope) { }
}