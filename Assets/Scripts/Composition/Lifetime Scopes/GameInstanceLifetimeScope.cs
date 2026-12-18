using UnityEngine;
using VContainer;
using VContainer.Unity;
using Zeke.Abilities.Indicators;
using Zeke.DamageSystem;
using Zeke.DamageSystem.VFX;
using Zeke.Entities;
using Zeke.Items;
using Zeke.Projectiles;
using Zeke.Scenes.Transitions;
using Zeke.StatusEffects;
using Zeke.TeamSystem;
using Zeke.VFX;

public class GameInstanceLifetimeScope : LifetimeScope
{
    [Header("Managers")]
    [SerializeField] private TransitionHandler transitionHandler;
    [SerializeField] private EntitySeparationController entitySeparationController;
    [SerializeField] private RunItemRegistry itemRegistry;
    [SerializeField] private RunLevelHandler runLevelHandler;
    [SerializeField] private RunDifficultyHandler runDifficultyHandler;
    [SerializeField] private MinionLevelHandler minionLevelHandler;
    [SerializeField] private Run run;
    [SerializeField] private TeamManager teamManager;
    [SerializeField] private PlayerProvider playerProvider;
    [SerializeField] private EnemySpawnDirector enemySpawnDirector;
    [SerializeField] private PlayerCameraController playerCameraController;

    [Header("Pools")]
    [SerializeField] private DamageableEventPool damageableEventPool;
    [SerializeField] private AbilityIndicatorPool abilityIndicatorPool;
    [SerializeField] private StatusEffectRendererPool statusEffectRendererPool;
    [SerializeField] private StatusEffectParticlesPool statusEffectParticlesPool;
    [SerializeField] private DamageableNumbersPool damageNumbersPool;
    [SerializeField] private HealthBarPool healthBarPool;
    [SerializeField] private ProjectilePool projectilePool;
    [SerializeField] private VFXGraphPool vfxPool;

    [Header("Canvas")]
    [SerializeField] private RunScreenCanvasView runScreenCanvas;
    [SerializeField] private RunWorldCanvasView runWorldCanvas;

    protected override void Configure(IContainerBuilder builder)
    {
        builder.RegisterInstance(new GameInstanceTransitionHandler(transitionHandler, this));

        builder.RegisterComponent(entitySeparationController);
        builder.RegisterComponent(itemRegistry);
        builder.RegisterComponent(runLevelHandler);
        builder.RegisterComponent(runDifficultyHandler);
        builder.RegisterComponent(minionLevelHandler);
        builder.RegisterComponent(run);
        builder.RegisterComponent(teamManager);
        builder.RegisterComponent(playerProvider).AsImplementedInterfaces();
        builder.RegisterComponent(enemySpawnDirector);
        builder.RegisterComponent(playerCameraController).As<IPlayerCamera>();

        builder.Register<RunEventBus>(Lifetime.Scoped);

        builder.RegisterComponent(damageableEventPool);
        builder.RegisterComponent(abilityIndicatorPool);
        builder.RegisterComponent(statusEffectRendererPool);
        builder.RegisterComponent(statusEffectParticlesPool);
        builder.RegisterComponent(damageNumbersPool);
        builder.RegisterComponent(healthBarPool);
        builder.RegisterComponent(projectilePool);
        builder.RegisterComponent(vfxPool);

        builder.RegisterComponent(runScreenCanvas).As<IRunScreenCanvas>();
        builder.RegisterComponent(runWorldCanvas).As<IRunWorldCanvas>();
    }
}