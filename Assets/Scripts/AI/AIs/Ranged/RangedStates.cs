using UnityEngine;
using Zeke.Abilities;
using Zeke.Abilities.Indicators;
using Zeke.Stats;

public class RangedIdleState : State
{
    private readonly RangedAI ai;

    public RangedIdleState(RangedAI ai)
    {
        this.ai = ai;
    }

    public override void Enter()
    {
        ai.EntityMove.StopMoving();
        ai.EntityAim.StopAiming();
    }

    public override void Update()
    {
        if (!ai.HasTarget)
        {
            if (ai.TryGetRandomTarget(out Transform foundTarget))
            {
                ai.SetTarget(foundTarget);
                ai.StateMachine.ChangeState(ai.FollowState);
            }
        }
        else
        {
            ai.StateMachine.ChangeState(ai.FollowState);
        }
    }
}

public class RangedFollowState : State
{
    private readonly RangedAI ai;

    public RangedFollowState(RangedAI ai)
    {
        this.ai = ai;
    }

    public override void Update()
    {
        if (!ai.HasTarget)
        {
            ai.StateMachine.ChangeState(ai.IdleState);
            return;
        }

        if (!ai.TryGetTargetDirection(out Vector2 targetDirection, out float distSqr))
        {
            ai.EntityMove.StopMoving();
            return;
        }

        ai.EntityAim.AimTowards(targetDirection);

        float attackRange = ai.Settings.AttackRange;
        AbilityType attackType = ai.Settings.AttackType;

        if (ai.TargetInRangeSqr(distSqr, attackRange * attackRange)
            && ai.InStartAttackAngle(targetDirection, ai.Settings.MinStartAttackAngle)
            && !ai.AbilityController.IsLocked(attackType)
            && ai.AbilityController.CanUseAbility(attackType))
        {
            ai.StateMachine.ChangeState(ai.AttackState);
            return;
        }

        float minChaseRange = ai.Settings.MinChaseRange;
        if (distSqr > minChaseRange * minChaseRange)
        {
            ai.EntityMove.MoveTowards(targetDirection);
        }
        else
        {
            ai.EntityMove.StopMoving();
        }
    }
}

public class RangedAttackState : State
{
    private enum AttackPhase
    {
        WindUp,
        Attack,
        Recover
    }

    private readonly RangedAI ai;
    private readonly AbilityIndicator abilityIndicator;
    private readonly StatMultiplier aimSpeedMultiplier;

    private AbilityType selectedAbility;
    private AttackPhase attackPhase = AttackPhase.WindUp;
    private float attackTimer;
    private float recoverTimer;

    public RangedAttackState(RangedAI ai, AbilityIndicator abilityIndicator)
    {
        this.ai = ai;
        this.abilityIndicator = abilityIndicator;
        aimSpeedMultiplier = new StatMultiplier(1f);
    }

    public override void Enter()
    {
        ai.EntityMove.StopMoving();
        ai.EntityAim.StopAiming();

        selectedAbility = ai.Settings.AttackType;
        attackPhase = AttackPhase.WindUp;
        attackTimer = 0f;
        recoverTimer = 0f;

        abilityIndicator?.Reset(ai.gameObject, ai.AttackIndicatorSpawn);

        aimSpeedMultiplier.UpdateMultiplier(ai.Settings.AimingSpeedMultiplier);
        ai.EntityAim.RotationSpeed.AddMultiplier(aimSpeedMultiplier);
    }

    public override void Update()
    {
        switch (attackPhase)
        {
            case AttackPhase.WindUp:
                UpdateWindUp();
                break;
            case AttackPhase.Attack:
                UpdateAttackPhase();
                break;
            case AttackPhase.Recover:
                UpdateRecover();
                break;
        }
    }

    public override void LateUpdate()
    {
        abilityIndicator?.LateUpdate();
    }

    public override void Exit()
    {
        abilityIndicator?.Disable();
        ai.EntityAim.RotationSpeed.RemoveMultiplier(aimSpeedMultiplier);
    }

    public override void Destroy()
    {
        if (abilityIndicator == null) return;

        if (ai.IndicatorPool == null)
        {
            abilityIndicator.Destroy();
        }
        else
        {
            abilityIndicator.Disable();
            ai.IndicatorPool.Return(abilityIndicator);
        }
    }

    private void UpdateWindUp()
    {
        if (ai.AbilityController.IsLocked(selectedAbility))
        {
            ai.StateMachine.ChangeState(ai.HasTarget ? ai.FollowState : ai.IdleState);
        }
        else if (abilityIndicator == null)
        {
            PerformAttack();
            attackPhase = AttackPhase.Attack;
            aimSpeedMultiplier.UpdateMultiplier(1f);
        }
        else
        {
            attackTimer += Time.deltaTime;
            abilityIndicator.Update();

            if (ai.HasTarget && ai.TryGetTargetDirection(out Vector2 direction, out _))
            {
                ai.EntityAim.AimTowards(direction);
            }
            else
            {
                ai.EntityAim.StopAiming();
            }

            if (attackTimer > abilityIndicator.FirstHideTime)
            {
                PerformAttack();
                attackPhase = AttackPhase.Attack;
                aimSpeedMultiplier.UpdateMultiplier(1f);
            }
        }
    }

    private void UpdateAttackPhase()
    {
        if (abilityIndicator != null)
        {
            attackTimer += Time.deltaTime;
            abilityIndicator.Update();

            if (attackTimer > abilityIndicator.LastHideTime)
            {
                attackPhase = AttackPhase.Recover;
            }
        }
        else
        {
            attackPhase = AttackPhase.Recover;
        }
    }

    private void UpdateRecover()
    {
        recoverTimer += Time.deltaTime;

        if (recoverTimer > ai.Settings.AttackRecover)
        {
            FinishAttack();
        }
    }

    private void PerformAttack()
    {
        ai.AbilityController.TryUseAbility(selectedAbility);
    }

    private void FinishAttack()
    {
        ai.StateMachine.ChangeState(ai.HasTarget ? ai.FollowState : ai.IdleState);
    }
}