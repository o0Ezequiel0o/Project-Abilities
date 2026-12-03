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


    [Header("Pools")]
    [SerializeField] private DamageableEventPool damageableEventPool;
    [SerializeField] private AbilityIndicatorPool abilityIndicatorPool;
    [SerializeField] private StatusEffectRendererPool statusEffectRendererPool;
    [SerializeField] private DamageableNumbersPool damageNumbersPool;

    protected override void Configure(IContainerBuilder builder)
    {
        builder.RegisterComponent(entitySeparationController);
        builder.RegisterComponent(itemRegistry);
        builder.RegisterComponent(runLevelHandler);

        builder.RegisterComponent(damageableEventPool);
        builder.RegisterComponent(abilityIndicatorPool);
        builder.RegisterComponent(statusEffectRendererPool);
        builder.RegisterComponent(damageNumbersPool);
    }
}