using UnityEngine;
using VContainer;
using Zeke.TeamSystem;

public abstract class CombatAI : BaseAI
{
    public TargetInfo Target { get; private set; }

    public virtual bool HasTarget => hasTrackedTarget
        ? hasTarget
        : (hasTarget && Target.gameObject != null && Target.gameObject.activeInHierarchy);

    public TeamManager TeamManager { get; private set; }

    private bool hasTarget;
    private bool hasTrackedTarget;

    private const float minDistSqr = 1e-10f;

    public readonly struct TargetInfo
    {
        public readonly Transform transform;
        public readonly GameObject gameObject;
        public readonly TeamIdentifier teamIdentifier;

        public TargetInfo(Transform transform, GameObject gameObject, TeamIdentifier teamIdentifier)
        {
            this.transform = transform;
            this.gameObject = gameObject;
            this.teamIdentifier = teamIdentifier;
        }
    }

    [Inject]
    public void Construct(TeamManager teamManager)
    {
        TeamManager = teamManager;
    }

    public void SetTarget(Transform newTarget)
    {
        if (hasTarget)
        {
            ClearTarget();
        }

        if (newTarget == null) return;

        GameObject targetobj = newTarget.gameObject;
        TeamIdentifier teamIdentifier = TeamManager.GetIdentifier(targetobj);

        if (teamIdentifier != null)
        {
            teamIdentifier.OnTeamChanged += OnTargetTeamChanged;
            teamIdentifier.OnRemoved += OnTargetRemoved;
            hasTrackedTarget = true;
        }
        else
        {
            hasTrackedTarget = false;
        }

        Target = new TargetInfo(newTarget, targetobj, teamIdentifier);
        hasTarget = true;
    }

    public void ClearTarget()
    {
        TeamIdentifier teamIdentifier = Target.teamIdentifier;
        if (teamIdentifier != null)
        {
            ClearTarget(teamIdentifier);
            return;
        }

        Target = default;
        hasTarget = false;
        hasTrackedTarget = false;
    }

    public bool TryGetTargetDirection(out Vector2 direction, out float distSqr)
    {
        Vector2 toTarget = Target.transform.position - CachedTransform.position;
        distSqr = toTarget.sqrMagnitude;

        if (distSqr <= minDistSqr)
        {
            direction = Vector2.zero;
            return false;
        }

        direction = toTarget / Mathf.Sqrt(distSqr);
        return true;
    }

    public bool TryGetRandomTarget(out Transform foundTarget)
    {
        GameObject enemy = TeamManager.GetRandomEnemy(gameObject);
        foundTarget = enemy != null ? enemy.transform : null;
        return foundTarget != null;
    }

    public bool TargetInRange(float attackRange)
    {
        return (Target.transform.position - CachedTransform.position).sqrMagnitude <= attackRange * attackRange;
    }

    public bool TargetInRangeSqr(float distSqr, float attackRangeSqr)
    {
        return distSqr <= attackRangeSqr;
    }

    public bool InStartAttackAngle(Vector2 targetDirection, float minAngle)
    {
        return Vector2.Angle(CachedTransform.up, targetDirection) < minAngle;
    }

    public bool InStartAttackAngle(float minAngle)
    {
        float angleDifference = Vector2.Angle(CachedTransform.up, Target.transform.position - CachedTransform.position);
        return angleDifference < minAngle;
    }

    protected override void Start()
    {
        base.Start();

        TeamIdentifier teamIdentifier = TeamManager.GetIdentifier(gameObject);

        if (teamIdentifier != null)
        {
            teamIdentifier.OnTeamChanged += OnTeamChanged;
        }
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
        ClearTarget();
    }

    private void OnTeamChanged(TeamIdentifier identifier)
    {
        if (!HasTarget) return;

        if (!TeamManager.IsEnemy(gameObject, Target.gameObject))
        {
            ClearTarget();
        }
    }

    private void OnTargetTeamChanged(TeamIdentifier identifier)
    {
        if (TeamManager.IsEnemy(gameObject, Target.gameObject)) return;

        ClearTarget(identifier);
    }

    private void OnTargetRemoved(TeamIdentifier identifier)
    {
        ClearTarget(identifier);
    }

    private void ClearTarget(TeamIdentifier teamIdentifier)
    {
        teamIdentifier.OnRemoved -= OnTargetRemoved;
        teamIdentifier.OnTeamChanged -= OnTargetTeamChanged;

        Target = default;
        hasTarget = false;
        hasTrackedTarget = false;
    }
}