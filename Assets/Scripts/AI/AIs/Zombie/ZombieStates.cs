using UnityEngine;
using Zeke.Abilities;
using Zeke.Abilities.Indicators;

public class ZombieIdleState : State
{
    private readonly ZombieAI ai;

    public ZombieIdleState(ZombieAI ai)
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

public class ZombieFollowState : State
{
    private readonly ZombieAI ai;
    private readonly float attackRangeSqr;
    private readonly float minStartAttackAngle;
    private readonly AbilityType attackType;

    public ZombieFollowState(ZombieAI ai)
    {
        this.ai = ai;

        float attackRange = ai.Settings.AttackRange;
        attackRangeSqr = attackRange * attackRange;
        minStartAttackAngle = ai.Settings.MinStartAttackAngle;
        attackType = ai.Settings.AttackType;
    }

    public override void Enter() { }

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

        if (ai.TargetInRangeSqr(distSqr, attackRangeSqr) && ai.InStartAttackAngle(targetDirection, minStartAttackAngle) 
            && !ai.AbilityController.IsLocked(attackType) && ai.AbilityController.CanUseAbility(attackType))
        {
            ai.StateMachine.ChangeState(ai.AttackState);
            return;
        }

        ai.EntityMove.MoveTowards(targetDirection);
    }
}

public class ZombieAttackState : State
{
    private enum AttackPhase { WindUp, Attack, Recover }

    private readonly ZombieAI ai;
    private readonly AbilityIndicator abilityIndicator;

    private AttackPhase attackPhase = AttackPhase.WindUp;
    private float attackTimer;
    private float recoverTimer;

    private AbilityType selectedAbilityType;

    public ZombieAttackState(ZombieAI ai, AbilityIndicator abilityIndicator)
    {
        this.ai = ai;
        this.abilityIndicator = abilityIndicator;
    }

    public override void Enter()
    {
        ai.EntityMove.StopMoving();
        ai.EntityAim.StopAiming();

        selectedAbilityType = ai.Settings.AttackType;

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
        if (ai.AbilityController.IsLocked(selectedAbilityType))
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

        if (recoverTimer > ai.Settings.AttackRecover)
        {
            FinishAttack();
        }
    }

    private void PerformAttack()
    {
        ai.AbilityController.TryUseAbility(selectedAbilityType);
    }

    private void FinishAttack()
    {
        ai.StateMachine.ChangeState(ai.HasTarget ? ai.FollowState : ai.IdleState);
    }
}