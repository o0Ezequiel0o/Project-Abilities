using UnityEngine;
using Zeke.TeamSystem;

public abstract class CombatAI : BaseAI
{
    public Transform Target
    {
        get => target;
        set
        {
            target = value;
            targetCollider = target != null ? target.GetComponent<Collider2D>() : null;
        }
    }

    public virtual bool HasTarget => target != null && target.gameObject.activeInHierarchy 
        && TeamManager.Instance.IsEnemy(gameObject, target.gameObject);

    private Transform target;
    private Collider2D targetCollider;

    public bool TryGetRandomTarget(out Transform foundTarget)
    {
        GameObject enemy = TeamManager.Instance.GetRandomEnemy(gameObject);
        foundTarget = enemy != null ? enemy.transform : null;
        return foundTarget != null;
    }

    public bool TargetInRange(float attackRange)
    {
        Vector3 targetPosition = GetClosestTargetPoint();
        return (targetPosition - transform.position).sqrMagnitude <= attackRange * attackRange;
    }

    public bool InStartAttackAngle(float minAngle)
    {
        float angleDifference = Vector2.Angle(transform.up, target.position - transform.position);
        return angleDifference < minAngle;
    }

    public Vector2 GetClosestTargetPoint()
    {
        return targetCollider != null
            ? targetCollider.ClosestPoint(transform.position)
            : target.position;
    }
}