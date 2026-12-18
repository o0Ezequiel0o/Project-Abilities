using System;
using UnityEngine;
using VContainer;
using Zeke.TeamSystem;
using static Unity.U2D.Physics.PhysicsShape;


#if UNITY_EDITOR
using UnityEditor;
#endif

public class CircleSpawnpoint : Spawnpoint
{
    [Header("Bounds")]
    [SerializeField] private float radius;

    private Vector3 RandomDirection => new Vector2(UnityEngine.Random.Range(-1f, 1f), UnityEngine.Random.Range(-1f, 1f)).normalized;
    private float RandomDistanceFromCenter => UnityEngine.Random.Range(0f, radius);

    private TeamManager teamManager;

    [Inject]
    public void Construct(TeamManager teamManager)
    {
        this.teamManager = teamManager;
    }

    protected override void ProcessBlockState(Action<bool> onFinishedProcessing, ContactFilter2D contactFilter)
    {
        Physics2D.OverlapCircle(transform.position, radius, contactFilter, hits);

        for (int i = 0; i < hits.Count; i++)
        {
            if (teamManager.IsEnemy(team, hits[i].gameObject))
            {
                onFinishedProcessing?.Invoke(true);
            }
        }

        onFinishedProcessing?.Invoke(false);
    }

    protected override bool TryGetSpawnPositionImmediately(out Vector3 position, ContactFilter2D contactFilter)
    {
        position = Vector3.zero;

        Physics2D.OverlapCircle(transform.position, radius, contactFilter, hits);

        for (int i = 0; i < hits.Count; i++)
        {
            if (teamManager.IsEnemy(team, hits[i].gameObject))
            {
                return false;
            }
        }

        position = GetRandomPositionInBounds();
        return true;
    }

    public override GameObject Spawn(GameObject prefab)
    {
        return Spawn(prefab, null);
    }

    public override GameObject Spawn(GameObject prefab, Transform parent)
    {
        return Spawn(prefab, GetRandomPositionInBounds(), Quaternion.identity, parent);
    }

    private Vector3 GetRandomPositionInBounds()
    {
        return transform.position + RandomDirection * RandomDistanceFromCenter;
    }

    #if UNITY_EDITOR

    void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(255f, 0f, 0f);
        Gizmos.DrawWireSphere(transform.position, radius);
        Handles.Label(transform.position, name);
    }

    #endif
}