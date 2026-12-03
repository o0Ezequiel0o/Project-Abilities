using UnityEngine;
using VContainer;
using VContainer.Unity;
using Zeke.Items;
using Zeke.SoundSystem;
using Zeke.UI.MenuManagment;

public class GameLifetimeScope : LifetimeScope
{
    [SerializeField] private MenuManager menuManager;
    [SerializeField] private WwiseCuePlayer wwiseCuePlayer;
    [SerializeField] private ItemRegistry itemRegistry;
    [SerializeField] private LevelRegistry levelRegistry;
    [SerializeField] private EnemyRegistry enemyRegistry;

    protected override void Configure(IContainerBuilder builder)
    {
        builder.RegisterComponent(menuManager);
        builder.RegisterComponent(wwiseCuePlayer);
        builder.RegisterComponent(itemRegistry);
        builder.RegisterComponent(levelRegistry);
        builder.RegisterComponent(enemyRegistry);
    }
}