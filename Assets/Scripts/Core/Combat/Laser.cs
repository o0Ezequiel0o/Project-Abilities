using System;
using System.Collections.Generic;
using UnityEngine;
using VContainer;
using Zeke.VFX;

public abstract class Laser : MonoBehaviour
{
    [Header("Visual")]
    [SerializeField] private LaserVFX laserVFX;
    [SerializeField] private GlobalPositionBurstVFX impactVFX;
    [SerializeField] private float impactVFXInterval;
    [SerializeField] private PlayImpactVFXMode playImpactVFX;

    [Header("Settings")]
    [SerializeField] protected LayerMask hitLayers;
    [SerializeField] protected LayerMask blockLayers;

    protected float armorPenetration;
    protected float procCoefficient;

    protected float damage = 0f;
    protected int maxPierce = 0;

    protected float tipDamageMultiplier = 0f;

    protected GameObject source;

    private float damageCooldown;
    private float damageTimer = 0f;

    private float tipVFXNextTimeStamp = 0f;

    private LaserVFX laserVFXinstance;

    private VFXGraphPool pool;

    private readonly List<RaycastHit2D> hits = new List<RaycastHit2D>();
    private readonly List<Collider2D> tipHits = new List<Collider2D>();
    private readonly HashSet<Collider2D> beamHitColliders = new HashSet<Collider2D>();
    private readonly List<TrackedEntity> trackedEntities = new List<TrackedEntity>();

    public struct TrackedEntity
    {
        public readonly GameObject gameObject;
        public readonly Transform transform;
        public readonly Collider2D collider;
        public float nextVFXTimeStamp;

        public TrackedEntity(GameObject gameObject, Transform transform, Collider2D collider, float nextVFXTimeStamp)
        {
            this.gameObject = gameObject;
            this.transform = transform;
            this.collider = collider;
            this.nextVFXTimeStamp = nextVFXTimeStamp;
        }
    }

    [Flags]
    private enum PlayImpactVFXMode
    {
        End = 1,
        Hit = 2,
    }

    [Inject]
    public void Construct(VFXGraphPool pool)
    {
        this.pool = pool;
    }

    public void SetLaserValues(GameObject source, float damage, int maxPierce, float damageCooldown, float armorPenetration, float procCoefficient, float tipDamageMultiplier)
    {
        this.source = source;
        this.damage = damage;

        this.armorPenetration = armorPenetration;
        this.procCoefficient = procCoefficient;

        this.maxPierce = maxPierce;
        this.damageCooldown = damageCooldown;

        this.tipDamageMultiplier = tipDamageMultiplier;
    }

    private void TryPlayImpactVFXAtTargetPoint(RaycastHit2D hit)
    {
        float time = Time.time;

        if (TryGetTrackedTarget(hit.collider, out int index))
        {
            TrackedEntity entity = trackedEntities[index];

            if (entity.nextVFXTimeStamp < time)
            {
                entity.nextVFXTimeStamp = time + impactVFXInterval;
                trackedEntities[index] = entity;

                PlayImpactVFXAtPosition(hit.point);
            }
        }
        else
        {
            float nextVFXTimeStamp = time + impactVFXInterval;
            Transform hitTransform = hit.transform;

            trackedEntities.Add(new TrackedEntity(hitTransform.gameObject, hitTransform, hit.collider, nextVFXTimeStamp));

            PlayImpactVFXAtPosition(hit.point);
        }
    }

    private void TryPlayImpactVFXAtCollider(Collider2D col, Vector2 endPos)
    {
        float time = Time.time;
        Vector2 impactPoint = col.ClosestPoint(endPos);

        if (TryGetTrackedTarget(col, out int index))
        {
            TrackedEntity entity = trackedEntities[index];

            if (entity.nextVFXTimeStamp < time)
            {
                entity.nextVFXTimeStamp = time + impactVFXInterval;
                trackedEntities[index] = entity;

                PlayImpactVFXAtPosition(impactPoint);
            }
        }
        else
        {
            Transform hitTransform = col.transform;
            trackedEntities.Add(new TrackedEntity(hitTransform.gameObject, hitTransform, col, time + impactVFXInterval));

            PlayImpactVFXAtPosition(impactPoint);
        }
    }

    private void PlayImpactVFXAtPosition(Vector3 position) => pool.GetGlobal(impactVFX).PlayAt(position);

    private bool TryGetTrackedTarget(Collider2D targetCollider, out int index)
    {
        index = -1;

        for (int i = trackedEntities.Count - 1; i >= 0; i--)
        {
            TrackedEntity entity = trackedEntities[i];

            if (entity.transform == null || !entity.gameObject.activeInHierarchy)
            {
                trackedEntities.RemoveAt(i);
            }
            else if (entity.collider == targetCollider)
            {
                index = i;
                return true;
            }
        }

        return false;
    }

    public void UpdateRenderingOnly(Vector3 position, Vector3 direction, float radius, float maxRange, float tipSizeRatio)
    {
        float distance = GetLaserDistance(position, direction, radius, maxRange);
        UpdateLaserRendering(position, direction, radius, distance, tipSizeRatio);
    }

    public void UpdateLaser(Vector3 position, Vector3 direction, float radius, float maxRange, float tipSizeRatio)
    {
        if (source == null) throw new Exception($"Laser source is null, perhaps you forgot to call {nameof(SetLaserValues)}?");

        damageTimer += Time.deltaTime;

        float laserDistance = UpdateCollision(position, direction, radius, maxRange, tipSizeRatio);
        UpdateLaserRendering(position, direction, radius, laserDistance, tipSizeRatio);

        if (damageTimer > damageCooldown) damageTimer = 0f;
    }

    protected bool InLayerMask(GameObject hit, LayerMask layerMask)
    {
        return (layerMask & 1 << hit.layer) != 0;
    }

    protected virtual bool OnCollision(GameObject hit, bool tipHit) => false;

    private readonly HashSet<Collider2D> tipHitSet = new HashSet<Collider2D>();
    private readonly HashSet<Collider2D> processedColliders = new HashSet<Collider2D>();

    public void UpdateLaser(Vector3 position, Vector2 direction, float radius, float maxRange, float tipSizeRatio)
    {
        if (source == null) throw new Exception($"Laser source is null, perhaps you forgot to call {nameof(SetLaserValues)}?");

        damageTimer += Time.deltaTime;

        float laserDistance = UpdateCollision(position, direction, radius, maxRange, tipSizeRatio);
        UpdateLaserRendering(position, direction, radius, laserDistance, tipSizeRatio);

        if (damageTimer >= damageCooldown)
        {
            damageTimer = damageCooldown > 0f ? damageTimer % damageCooldown : 0f;
        }
    }

    private float UpdateCollision(Vector3 position, Vector2 direction, float radius, float maxRange, float tipSizeRatio)
    {
        hits.Clear();
        tipHits.Clear();
        tipHitSet.Clear();
        processedColliders.Clear();

        Vector2 origin = position;
        direction = direction.normalized;

        int targetsPierced = 0;
        float finalDistance = maxRange;
        int beamHitCount = 0;

        bool canDamage = damageTimer >= damageCooldown;

        ContactFilter2D hitAndBlockFilter = new ContactFilter2D { layerMask = hitLayers | blockLayers, useLayerMask = true };
        Physics2D.CircleCast(origin, radius, direction, hitAndBlockFilter, hits, maxRange);

        for (int i = 0; i < hits.Count; i++)
        {
            GameObject hitObject = hits[i].collider.gameObject;
            if (hitObject == source) continue;

            if (InLayerMask(hitObject, blockLayers))
            {
                finalDistance = hits[i].distance;
                beamHitCount = i + 1;
                break;
            }

            if (InLayerMask(hitObject, hitLayers))
            {
                targetsPierced += 1;
                beamHitCount = i + 1;

                if (targetsPierced > maxPierce)
                {
                    finalDistance = hits[i].distance;
                    break;
                }
            }
        }

        if (!canDamage) return finalDistance;

        Vector2 endPos = origin + (direction * finalDistance);
        float tipSize = radius * tipSizeRatio;

        ContactFilter2D tipFilter = new ContactFilter2D { layerMask = hitLayers, useLayerMask = true };

        Physics2D.OverlapCircle(endPos, tipSize, tipFilter, tipHits);

        for (int i = 0; i < tipHits.Count; i++)
        {
            Collider2D col = tipHits[i];
            if (col.gameObject != source)
            {
                tipHitSet.Add(col);
            }
        }

        for (int i = 0; i < beamHitCount; i++)
        {
            Collider2D col = hits[i].collider;
            GameObject hitObject = col.gameObject;

            if (hitObject == source || !processedColliders.Add(col)) continue;

            if (InLayerMask(hitObject, blockLayers))
            {
                OnCollision(hitObject, false);
                break;
            }

            if (InLayerMask(hitObject, hitLayers))
            {
                bool isTipHit = tipHitSet.Contains(col);

                if (OnCollision(hitObject, isTipHit))
                {
                    TryPlayImpactVFXAtTargetPoint(hits[i]);
                }
            }
        }

        for (int i = 0; i < tipHits.Count; i++)
        {
            Collider2D col = tipHits[i];
            GameObject hitObject = col.gameObject;
            if (hitObject == source || !processedColliders.Add(col)) continue;

            if (OnCollision(hitObject, true))
            {
                TryPlayImpactVFXAtCollider(col, endPos);
            }
        }

        return finalDistance;
    }

    private void UpdateLaserRendering(Vector3 position, Vector3 direction, float radius, float distance, float tipSizeRatio)
    {
        Vector3 dir = ((Vector2)direction).normalized;
        Vector3 endPosition = position + (dir * distance);
        float width = radius * 2f;

        if (laserVFXinstance == null)
        {
            laserVFXinstance = pool.Get(laserVFX);
            laserVFXinstance.UpdateValues(position, endPosition, width, tipSizeRatio);
            laserVFXinstance.gameObject.SetActive(true);
            laserVFXinstance.Play();
        }
        else
        {
            laserVFXinstance.UpdateValues(position, endPosition, width, tipSizeRatio);
        }

        if ((playImpactVFX & PlayImpactVFXMode.End) != 0)
        {
            float time = Time.time;

            if (tipVFXNextTimeStamp < time)
            {
                pool.GetGlobal(impactVFX).PlayAt(endPosition);
                tipVFXNextTimeStamp = time + impactVFXInterval;
            }
        }
    }

    private float GetLaserDistance(Vector3 position, Vector2 direction, float radius, float maxRange)
    {
        hits.Clear();

        Vector2 origin = position;
        direction = direction.normalized;

        int targetsPierced = 0;

        ContactFilter2D contactFilter = new ContactFilter2D { layerMask = hitLayers | blockLayers, useLayerMask = true };
        Physics2D.CircleCast(origin, radius, direction, contactFilter, hits, maxRange);

        for (int i = 0; i < hits.Count; i++)
        {
            GameObject hitObject = hits[i].collider.gameObject;

            if (hitObject == source) continue;

            if (InLayerMask(hitObject, blockLayers))
            {
                return hits[i].distance;
            }

            if (InLayerMask(hitObject, hitLayers))
            {
                targetsPierced += 1;

                if (targetsPierced > maxPierce)
                {
                    return hits[i].distance;
                }
            }
        }

        return maxRange;
    }

    private void Awake()
    {
        transform.localScale = new Vector3(transform.localScale.x, 1f, transform.localScale.z);
    }

    private void OnDisable()
    {
        if (laserVFXinstance != null)
        {
            laserVFXinstance.Stop();
            laserVFXinstance = null;
        }
    }
}