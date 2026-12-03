using System;
using UnityEngine;
using Zeke.Abilities;
using Zeke.TeamSystem;
using Zeke.Entities;

public class TurretAI : CombatAI, IEntityController
{
    [Header("Dependency")]
    [SerializeField] private TurretAISettings settings;

    [Space]

    [SerializeField] private EntityAim entityAim;
    [SerializeField] private AbilityController abilityController;

    public override State DefaultState => IdleState;

    public TurretAISettings Settings => settings;
    public EntityAim EntityAim => entityAim;
    public AbilityController AbilityController => abilityController;
    public Predicate<GameObject> TargetFilter { get; private set; }

    public TurretIdleState IdleState { get; private set; }
    public TurretAttackState AttackState { get; private set; }

    private void Reset()
    {
        entityAim = GetComponentInChildren<EntityAim>();
        abilityController = GetComponentInChildren<AbilityController>();
    }

    protected override void Start()
    {
        base.Start();
        TargetFilter = candidateTarget => TeamManager.IsEnemy(gameObject, candidateTarget);
    }

    protected override void CreateStates()
    {
        IdleState = new TurretIdleState(this);
        AttackState = new TurretAttackState(this);
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
        IdleState?.Destroy();
        AttackState?.Destroy();
    }

    public bool TargetOutOfRange() => !TargetInRange(settings.Range);
}