using UnityEngine;
using VContainer;
using Zeke.TeamSystem;

public abstract class CombatAI : BaseAI
{
    public TargetInfo Target { get; private set; }

    public virtual bool HasTarget => Target.gameObject != null && Target.gameObject.activeInHierarchy;

    public TeamManager TeamManager { get; private set; }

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

    private Transform cachedTransform;

    [Inject]
    public void Construct(TeamManager teamManager)
    {
        TeamManager = teamManager;
    }

    public void SetTarget(Transform newTarget)
    {
        if (Target.gameObject != null)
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
        }

        Target = new TargetInfo(newTarget, targetobj, teamIdentifier);
    }

    public void ClearTarget()
    {
        TeamIdentifier teamIdentifier = Target.teamIdentifier;
        if (teamIdentifier != null) ClearTarget(teamIdentifier);
    }

    public bool TryGetRandomTarget(out Transform foundTarget)
    {
        GameObject enemy = TeamManager.GetRandomEnemy(gameObject);
        foundTarget = enemy != null ? enemy.transform : null;
        return foundTarget != null;
    }

    public bool TargetInRange(float attackRange)
    {
        return (Target.transform.position - cachedTransform.position).sqrMagnitude <= attackRange * attackRange;
    }

    public bool InStartAttackAngle(float minAngle)
    {
        float angleDifference = Vector2.Angle(cachedTransform.up, Target.transform.position - cachedTransform.position);
        return angleDifference < minAngle;
    }

    protected virtual void Awake()
    {
        cachedTransform = transform;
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
        if (Target.gameObject == null) return;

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
    }
}