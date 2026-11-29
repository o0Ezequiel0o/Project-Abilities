using System;
using UnityEngine;
using Zeke.Abilities;
using Zeke.Abilities.Indicators;
using Zeke.TeamSystem;

public class RobotBossIdleState : State
{
    private readonly RobotBossAI ai;

    public RobotBossIdleState(RobotBossAI ai)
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
                ai.Target = foundTarget;
                ai.StateMachine.ChangeState(ai.FollowState);
            }
        }
        else
        {
            ai.StateMachine.ChangeState(ai.FollowState);
        }
    }
}

public class RobotBossFollowState : State
{
    private readonly RobotBossAI ai;

    public RobotBossFollowState(RobotBossAI ai)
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

        Vector2 targetDirection = (ai.Target.position - ai.transform.position).normalized;
        ai.EntityAim.AimTowards(targetDirection);

        if (ai.InStartAttackAngle(ai.Settings.MinStartAttackAngle))
        {
            if (ai.TargetInRange(ai.Settings.SecondaryAttackRange))
            {
                if (ai.AbilityController.CanUseAbility(ai.Settings.SecondaryAttackType))
                {
                    ai.StateMachine.ChangeState(ai.SecondaryAttackState);
                    return;
                }
            }

            if (ai.TargetInRange(ai.Settings.PrimaryStartRange))
            {
                if (ai.AbilityController.CanUseAbility(ai.Settings.PrimaryAttackType))
                {
                    ai.StateMachine.ChangeState(ai.PrimaryAttackState);
                    return;
                }
            }
        }

        ai.EntityMove.MoveTowards(targetDirection);
    }
}

public class RobotBossPrimaryAttackState : State
{
    private enum AttackPhase
    {
        WindUp,
        Attack,
        Recover
    }

    private readonly RobotBossAI ai;
    private readonly AbilityIndicator abilityIndicator;

    private AbilityType selectedAbility;
    private AttackPhase attackPhase = AttackPhase.WindUp;
    private float attackTimer;
    private float recoverTimer;

    public RobotBossPrimaryAttackState(RobotBossAI ai, AbilityIndicator abilityIndicator)
    {
        this.ai = ai;
        this.abilityIndicator = abilityIndicator;
    }

    public override void Enter()
    {
        ai.EntityMove.StopMoving();
        ai.EntityAim.StopAiming();

        selectedAbility = ai.Settings.PrimaryAttackType;
        attackPhase = AttackPhase.WindUp;
        attackTimer = 0f;
        recoverTimer = 0f;

        abilityIndicator?.Reset(ai.gameObject, ai.AttackIndicatorSpawn);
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
    }

    public override void Destroy()
    {
        if (abilityIndicator == null) return;

        if (AbilityIndicatorPool.IsNull)
        {
            abilityIndicator.Destroy();
        }
        else
        {
            abilityIndicator.Disable();
            AbilityIndicatorPool.Instance.Return(abilityIndicator);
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
        }
        else
        {
            attackTimer += Time.deltaTime;
            abilityIndicator.Update();

            if (attackTimer > abilityIndicator.FirstHideTime)
            {
                PerformAttack();
                attackPhase = AttackPhase.Attack;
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

        if (recoverTimer > ai.Settings.PrimaryAttackRecover)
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

public class RobotBossSecondaryAttackState : State
{
    private enum AttackPhase
    {
        WindUp,
        Track
    }

    private readonly RobotBossAI ai;
    private readonly AbilityIndicator abilityIndicator;
    private readonly Predicate<GameObject> targetFilter;

    private AbilityType selectedAbility;
    private AttackPhase attackPhase = AttackPhase.WindUp;
    private float attackTimer;

    public RobotBossSecondaryAttackState(RobotBossAI ai, AbilityIndicator abilityIndicator)
    {
        this.ai = ai;
        this.abilityIndicator = abilityIndicator;
        targetFilter = TargetFilter;
    }

    public override void Enter()
    {
        ai.EntityMove.StopMoving();
        ai.EntityAim.StopAiming();

        selectedAbility = ai.Settings.SecondaryAttackType;
        attackPhase = AttackPhase.WindUp;
        attackTimer = 0f;

        abilityIndicator?.Reset(ai.gameObject, ai.AttackIndicatorSpawn);
    }

    public override void Update()
    {
        switch (attackPhase)
        {
            case AttackPhase.WindUp:
                UpdateWindUp();
                break;
            case AttackPhase.Track:
                UpdateTrackPhase();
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
    }

    public override void Destroy()
    {
        if (abilityIndicator == null) return;

        if (AbilityIndicatorPool.IsNull)
        {
            abilityIndicator.Destroy();
        }
        else
        {
            abilityIndicator.Disable();
            AbilityIndicatorPool.Instance.Return(abilityIndicator);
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
            attackPhase = AttackPhase.Track;
        }
        else
        {
            attackTimer += Time.deltaTime;
            abilityIndicator.Update();

            if (attackTimer > abilityIndicator.FirstHideTime)
            {
                PerformAttack();
                attackPhase = AttackPhase.Track;
            }
        }
    }

    private void UpdateTrackPhase()
    {
        abilityIndicator?.Update();

        if (!ai.HasTarget)
        {
            ai.Target = TargetAwareness.GetClosestTargetToDirection(
                ai.transform.position,
                ai.EntityAim.AimDirection,
                ai.Settings.SecondaryAttackRange,
                ai.Settings.TargetLayers,
                ai.Settings.BlockLayers,
                targetFilter
            );
        }

        if (ai.HasTarget)
        {
            Vector2 targetDirection = (ai.Target.position - ai.transform.position).normalized;
            ai.EntityAim.AimTowards(targetDirection);
        }

        if (ai.AbilityController.TryGetAbility(selectedAbility, out IAbility ability))
        {
            if (!ability.DurationActive)
            {
                FinishAttack();
            }
        }
        else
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

    private bool TargetFilter(GameObject candidateTarget)
    {
        if (candidateTarget == ai.gameObject) return false;
        if (TeamManager.Instance.IsAlly(ai.gameObject, candidateTarget)) return false;
        return true;
    }
}