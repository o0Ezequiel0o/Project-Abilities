using UnityEngine;
using Zeke.Abilities;
using Zeke.Abilities.Indicators;
using Zeke.Entities;
using VContainer;

public class RangedAI : CombatAI, IEntityController
{
    [Header("Dependency")]
    [SerializeField] private RangedAISettings settings;
    [SerializeField] private AbilityIndicatorDB abilityIndicatorDB;

    [Space]

    [SerializeField] private Transform attackIndicatorSpawn;

    [Space]

    [SerializeField] private EntityMove entityMove;
    [SerializeField] private EntityAim entityAim;
    [SerializeField] private AbilityController abilityController;

    public override State DefaultState => IdleState;

    public RangedAISettings Settings => settings;
    public Transform AttackIndicatorSpawn => attackIndicatorSpawn;
    public EntityMove EntityMove => entityMove;
    public EntityAim EntityAim => entityAim;
    public AbilityController AbilityController => abilityController;

    public RangedIdleState IdleState { get; private set; }
    public RangedFollowState FollowState { get; private set; }
    public RangedAttackState AttackState { get; private set; }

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

        IdleState = new RangedIdleState(this);
        FollowState = new RangedFollowState(this);
        AttackState = new RangedAttackState(this, indicator);
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
        IdleState?.Destroy();
        FollowState?.Destroy();
        AttackState?.Destroy();
    }
}