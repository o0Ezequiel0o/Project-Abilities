using UnityEngine;
using VContainer;
using VContainer.Unity;
using Zeke.Items;
using Zeke.SoundSystem;

public class GameLifetimeScope : LifetimeScope
{
    [SerializeField] private WwiseCuePlayer wwiseCuePlayer;
    [SerializeField] private ItemRegistry itemRegistry;
    [SerializeField] private LevelRegistry levelRegistry;
    [SerializeField] private EnemyRegistry enemyRegistry;

    protected override void Configure(IContainerBuilder builder)
    {
        builder.RegisterComponent(wwiseCuePlayer);
        builder.RegisterComponent(itemRegistry);
        builder.RegisterComponent(levelRegistry);
        builder.RegisterComponent(enemyRegistry);
    }
}