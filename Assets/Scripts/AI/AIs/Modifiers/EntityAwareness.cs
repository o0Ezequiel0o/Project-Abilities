using UnityEngine;
using VContainer;
using Zeke.DamageSystem;
using Zeke.TeamSystem;

[RequireComponent(typeof(CombatAI), typeof(Damageable))]
public class EntityAwareness : MonoBehaviour
{
    [Header("Dependency")]
    [SerializeField] private CombatAI ai;
    [SerializeField] private Damageable damageable;

    [Header("Awareness Settings")]
    [SerializeField] private float awarenessRadius = 15f;
    [SerializeField, Range(0.1f, 1f)] private float switchDistanceRatio = 0.8f;

    [Header("Awareness Performance")]
    [SerializeField] private float checkInterval = 0.2f;

    private TeamManager teamManager;

    private float awarenessTimer = 0f;

    [Inject]
    public void Construct(TeamManager teamManager)
    {
        this.teamManager = teamManager;
    }

    private void Reset()
    {
        ai = GetComponent<CombatAI>();
        damageable = GetComponent<Damageable>();
    }

    private void Awake()
    {
        damageable.onPostTakeDamage.Subscribe(OnDamageTaken);
    }

    private void OnDestroy()
    {
        damageable.onPostTakeDamage.Unsubscribe(OnDamageTaken);
    }

    private void Update()
    {
        awarenessTimer += Time.deltaTime;

        if (awarenessTimer >= checkInterval)
        {
            UpdateAwareness();
            awarenessTimer = 0f;
        }
    }

    private void UpdateAwareness()
    {
        if (!ai.HasTarget) return;

        GameObject candidate = teamManager.GetClosestEnemy(gameObject, awarenessRadius);

        if (candidate != null)
        {
            ReevaluateTarget(candidate);
        }
    }

    private void OnDamageTaken(IPostDealDamageEvent damageEvent)
    {
        if (damageEvent.Source.dealer != null && teamManager.IsEnemy(damageEvent.Source.dealer, gameObject))
        {
            ReevaluateTarget(damageEvent.Source.dealer);
        }
    }

    private void ReevaluateTarget(GameObject candidate)
    {
        if (ai.HasTarget && CandidateIsCloser(ai.Target.transform, candidate.transform))
        {
            ai.SetTarget(candidate.transform);
        }
    }

    private bool CandidateIsCloser(Transform target, Transform candidate)
    {
        Vector3 selfPosition = ai.CachedTransform.position;
        float currentTargetSqrDistance = ((Vector2)(target.position - selfPosition)).sqrMagnitude;
        float candidateTargetSqrDistance = ((Vector2)(candidate.position - selfPosition)).sqrMagnitude;

        float threshold = switchDistanceRatio * switchDistanceRatio;
        return candidateTargetSqrDistance < currentTargetSqrDistance * threshold;
    }
}