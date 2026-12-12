using UnityEngine;

public class TurretIdleState : State
{
    private readonly TurretAI ai;

    public TurretIdleState(TurretAI ai)
    {
        this.ai = ai;
    }

    public override void Enter()
    {
        ai.ClearTarget();
        ai.EntityAim.StopAiming();
    }

    public override void Update()
    {
        if (TargetAwareness.TryGetClosestTargetToDirection(ai.CachedTransform.position, ai.EntityAim.AimDirection, ai.Settings.Range, ai.Settings.TargetLayers,
            ai.Settings.BlockLayers, ai.TargetFilter, out Transform foundTarget) && !ai.AbilityController.IsLocked(ai.Settings.AttackType))
        {
            ai.SetTarget(foundTarget);
            ai.StateMachine.ChangeState(ai.AttackState);
        }
    }
}

public class TurretAttackState : State
{
    private readonly TurretAI ai;

    public TurretAttackState(TurretAI ai)
    {
        this.ai = ai;
    }

    public override void Update()
    {
        if (!ai.HasTarget || ai.TargetOutOfRange())
        {
            ai.StateMachine.ChangeState(ai.IdleState);
            return;
        }

        Vector2 targetDirection = (ai.Target.transform.position - ai.CachedTransform.position).normalized;
        ai.EntityAim.AimTowards(targetDirection);

        if (TargetAwareness.AnyTargetInLineOfSight(ai.CachedTransform.position, ai.EntityAim.AimDirection, ai.Settings.Range, ai.Settings.TargetLayers, ai.TargetFilter, false))
        {
            ai.AbilityController.TryUseAbility(ai.Settings.AttackType);
        }
    }
}