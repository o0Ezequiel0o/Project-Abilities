using UnityEngine;
using Zeke.Abilities;
using Zeke.Abilities.Indicators;
using Zeke.TeamSystem;
using Zeke.DamageSystem;
using Zeke.Entities;
using VContainer;

public class RobotBossAI : CombatAI, IEntityController
{
    [Header("Dependency")]
    [SerializeField] private RobotBossAISettings settings;
    [SerializeField] private AbilityIndicatorDB abilityIndicatorDB;

    [Space]

    [SerializeField] private Transform attackIndicatorSpawn;

    [Space]

    [SerializeField] private Damageable damageable;
    [SerializeField] private EntityMove entityMove;
    [SerializeField] private EntityAim entityAim;
    [SerializeField] private AbilityController abilityController;

    public override State DefaultState => IdleState;

    public RobotBossAISettings Settings => settings;
    public Transform AttackIndicatorSpawn => attackIndicatorSpawn;
    public EntityMove EntityMove => entityMove;
    public EntityAim EntityAim => entityAim;
    public AbilityController AbilityController => abilityController;

    public RobotBossIdleState IdleState { get; private set; }
    public RobotBossFollowState FollowState { get; private set; }
    public RobotBossPrimaryAttackState PrimaryAttackState { get; private set; }
    public RobotBossSecondaryAttackState SecondaryAttackState { get; private set; }

    public AbilityIndicatorPool IndicatorPool { get; private set; }

    [Inject]
    public void Construct(AbilityIndicatorPool indicatorPool)
    {
        IndicatorPool = indicatorPool;
    }

    private void Reset()
    {
        damageable = GetComponentInChildren<Damageable>();
        entityMove = GetComponentInChildren<EntityMove>();
        entityAim = GetComponentInChildren<EntityAim>();
        abilityController = GetComponentInChildren<AbilityController>();
    }

    private void Awake()
    {
        damageable.onTakenDamage.Subscribe(OnDamageTaken);
    }

    protected override void CreateStates()
    {
        AbilityIndicator primaryIndicator = IndicatorPool.Get(abilityController, settings.PrimaryAttackType, gameObject, attackIndicatorSpawn);
        AbilityIndicator secondaryIndicator = IndicatorPool.Get(abilityController, settings.SecondaryAttackType, gameObject, attackIndicatorSpawn);

        IdleState = new RobotBossIdleState(this);
        FollowState = new RobotBossFollowState(this);
        PrimaryAttackState = new RobotBossPrimaryAttackState(this, primaryIndicator);
        SecondaryAttackState = new RobotBossSecondaryAttackState(this, secondaryIndicator);
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
        IdleState?.Destroy();
        FollowState?.Destroy();
        PrimaryAttackState?.Destroy();
        SecondaryAttackState?.Destroy();
    }

    private void OnDamageTaken(Damageable.IDealtDamageEvent damageEvent)
    {
        if (TeamManager.Instance.IsAlly(damageEvent.SourceUser, gameObject)) return;
        if (damageEvent.SourceUser == null) return;

        if (HasTarget)
        {
            float currentTargetSqrDistance = (GetClosestTargetPoint() - (Vector2)transform.position).sqrMagnitude;
            float attackerTargetSqrDistance = (damageEvent.SourceUser.transform.position - transform.position).sqrMagnitude;

            if (attackerTargetSqrDistance > currentTargetSqrDistance) return;
        }

        Target = damageEvent.SourceUser.transform;
    }
}