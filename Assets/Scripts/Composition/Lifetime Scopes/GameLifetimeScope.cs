using UnityEngine;
using VContainer;
using VContainer.Unity;
using Zeke.Items;
using Zeke.Scenes.Transitions;
using Zeke.SoundSystem;
using Zeke.Tooltips;
using Zeke.UI.MenuManagment;

public class GameLifetimeScope : LifetimeScope
{
    [SerializeField] private TransitionHandler transitionHandler;
    [SerializeField] private Tooltip tooltip;
    [SerializeField] private MenuManager menuManager;
    [SerializeField] private WwiseCuePlayer wwiseCuePlayer;
    [SerializeField] private ItemRegistry itemRegistry;
    [SerializeField] private LevelRegistry levelRegistry;
    [SerializeField] private EnemyRegistry enemyRegistry;

    protected override void Configure(IContainerBuilder builder)
    {
        builder.RegisterInstance(new GameTransitionHandler(transitionHandler, this));

        builder.RegisterComponent(tooltip);
        builder.RegisterComponent(menuManager);
        builder.RegisterComponent(wwiseCuePlayer).As<ICuePlayer>();
        builder.RegisterComponent(itemRegistry);
        builder.RegisterComponent(levelRegistry);
        builder.RegisterComponent(enemyRegistry);
    }
}