using UnityEngine;
using Zeke.Abilities;

public class TurretIdleState : State
{
    private readonly TurretAI ai;
    private readonly AbilityType attackType;

    public TurretIdleState(TurretAI ai)
    {
        this.ai = ai;
        attackType = ai.Settings.AttackType;
    }

    public override void Enter()
    {
        ai.ClearTarget();
        ai.EntityAim.StopAiming();
    }

    public override void Update()
    {
        if (ai.AbilityController.IsLocked(attackType)) return;

        if (TargetAwareness.TryGetClosestTargetToDirection(ai.CachedTransform.position, ai.EntityAim.AimDirection, ai.Settings.Range, ai.Settings.TargetLayers,
            ai.Settings.BlockLayers, ai.TargetFilter, out Transform foundTarget))
        {
            ai.SetTarget(foundTarget);
            ai.StateMachine.ChangeState(ai.AttackState);
        }
    }
}

public class TurretAttackState : State
{
    private readonly TurretAI ai;
    private readonly float range;
    private readonly float rangeSqr;
    private readonly AbilityType attackType;

    public TurretAttackState(TurretAI ai)
    {
        this.ai = ai;
        range = ai.Settings.Range;
        rangeSqr = range * range;
        attackType = ai.Settings.AttackType;
    }

    public override void Update()
    {
        if (!ai.HasTarget || !ai.TryGetTargetDirection(out Vector2 targetDirection, out float distSqr) || !ai.TargetInRangeSqr(distSqr, rangeSqr))
        {
            ai.StateMachine.ChangeState(ai.IdleState);
            return;
        }

        ai.EntityAim.AimTowards(targetDirection);

        if (TargetAwareness.AnyTargetInLineOfSight(ai.CachedTransform.position, ai.EntityAim.AimDirection, range, ai.Settings.TargetLayers, ai.TargetFilter, false))
        {
            ai.AbilityController.TryUseAbility(attackType);
        }
    }
}