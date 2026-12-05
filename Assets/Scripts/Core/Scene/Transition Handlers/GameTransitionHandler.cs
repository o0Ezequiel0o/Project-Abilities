using VContainer.Unity;
using Zeke.Scenes.Transitions;

public sealed class GameTransitionHandler : ScopedTransitionHandler
{
    public GameTransitionHandler(TransitionHandler handler, LifetimeScope scope) : base(handler, scope) { }
}