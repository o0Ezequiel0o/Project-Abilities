using UnityEngine;
using VContainer;
using Zeke.Abilities;
using Zeke.Abilities.Indicators;
using Zeke.Entities;

public class ZombieAI : CombatAI
{
    [Header("Dependency")]
    [SerializeField] private ZombieAISettings settings;
    [SerializeField] private AbilityIndicatorDB abilityIndicatorDB;

    [Space]

    [SerializeField] private Transform attackIndicatorSpawn;

    [Space]

    [SerializeField] private EntityMove entityMove;
    [SerializeField] private EntityAim entityAim;
    [SerializeField] private AbilityController abilityController;

    public override State DefaultState => IdleState;

    public ZombieAISettings Settings => settings;
    public Transform AttackIndicatorSpawn => attackIndicatorSpawn;
    public EntityMove EntityMove => entityMove;
    public EntityAim EntityAim => entityAim;
    public AbilityController AbilityController => abilityController;

    public ZombieIdleState IdleState { get; private set; }
    public ZombieFollowState FollowState { get; private set; }
    public ZombieAttackState AttackState { get; private set; }

    public AbilityIndicatorPool IndicatorPool { get; private set; }

    [Inject]
    public void Construct(AbilityIndicatorPool indicatorPool)
    {
        IndicatorPool = indicatorPool;
    }

    private void Reset()
    {
        entityMove = GetComponentInChildren<EntityMove>();
        entityAim = GetComponentInChildren<EntityAim>();
        abilityController = GetComponentInChildren<AbilityController>();
    }

    protected override void CreateStates()
    {
        AbilityIndicator indicator = IndicatorPool.Get(abilityController, settings.AttackType, gameObject, attackIndicatorSpawn);

        IdleState = new ZombieIdleState(this);
        FollowState = new ZombieFollowState(this);
        AttackState = new ZombieAttackState(this, indicator);
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
        IdleState?.Destroy();
        FollowState?.Destroy();
        AttackState?.Destroy();
    }
}