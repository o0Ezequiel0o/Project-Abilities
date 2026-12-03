using UnityEngine;
using VContainer;
using VContainer.Unity;
using Zeke.Abilities.Indicators;
using Zeke.DamageSystem;
using Zeke.DamageSystem.VFX;
using Zeke.Entities;
using Zeke.Items;
using Zeke.StatusEffects;

public class GameInstanceLifetimeScope : LifetimeScope
{
    [Header("Managers")]
    [SerializeField] private EntitySeparationController entitySeparationController;
    [SerializeField] private RunItemRegistry itemRegistry;
    [SerializeField] private RunLevelHandler runLevelHandler;
    [SerializeField] private Run run;

    [Header("Pools")]
    [SerializeField] private DamageableEventPool damageableEventPool;
    [SerializeField] private AbilityIndicatorPool abilityIndicatorPool;
    [SerializeField] private StatusEffectRendererPool statusEffectRendererPool;
    [SerializeField] private StatusEffectParticlesPool statusEffectParticlesPool;
    [SerializeField] private DamageableNumbersPool damageNumbersPool;
    [SerializeField] private HealthBarPool healthBarPool;

    [Header("Canvas")]
    [SerializeField] private RunScreenCanvasView runScreenCanvas;
    [SerializeField] private RunWorldCanvasView runWorldCanvas;

    protected override void Configure(IContainerBuilder builder)
    {
        builder.RegisterComponent(entitySeparationController);
        builder.RegisterComponent(itemRegistry);
        builder.RegisterComponent(runLevelHandler);
        builder.RegisterComponent(run);

        builder.RegisterComponent(damageableEventPool);
        builder.RegisterComponent(abilityIndicatorPool);
        builder.RegisterComponent(statusEffectRendererPool);
        builder.RegisterComponent(statusEffectParticlesPool);
        builder.RegisterComponent(damageNumbersPool);
        builder.RegisterComponent(healthBarPool);

        builder.RegisterComponent(runScreenCanvas).As<IRunScreenCanvas>();
        builder.RegisterComponent(runWorldCanvas).As<IRunWorldCanvas>();
    }
}