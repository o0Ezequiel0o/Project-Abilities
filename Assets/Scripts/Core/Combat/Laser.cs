using System;
using System.Collections.Generic;
using UnityEngine;
using VContainer;
using Zeke.VFX;

public abstract class Laser : MonoBehaviour
{
    [Header("Visual")]
    [SerializeField] private LaserVFX laserVFX;
    [SerializeField] private OneShotVFX impactVFX;
    [SerializeField] private float impactVFXInterval;

    [Header("Settings")]
    [SerializeField] protected LayerMask hitLayers;
    [SerializeField] protected LayerMask blockLayers;

    [Space]

    [SerializeField] private PlayImpactVFXMode playImpactVFX;

    protected float armorPenetration;
    protected float procCoefficient;

    protected float damage = 0f;
    protected int maxPierce = 0;

    protected GameObject source;

    private float damageCooldown;
    private float damageTimer = 0f;

    private float tipVFXNextTimeStamp = 0f;

    private OneShotVFX tipVFXinstance;
    private LaserVFX laserVFXinstance;

    private VFXGraphPool pool;

    private readonly List<RaycastHit2D> hits = new List<RaycastHit2D>();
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
        End = 1 << 0,
        Hit = 1 << 1,
    }

    [Inject]
    public void Construct(VFXGraphPool pool)
    {
        this.pool = pool;
    }

    public void SetLaserValues(GameObject source, float damage, int maxPierce, float damageCooldown, float armorPenetration, float procCoefficient)
    {
        this.source = source;
        this.damage = damage;

        this.armorPenetration = armorPenetration;
        this.procCoefficient = procCoefficient;

        this.maxPierce = maxPierce;
        this.damageCooldown = damageCooldown;
    }

    private void TryPlayImpactVFXAtTargetPoint(RaycastHit2D hit)
    {
        float time = Time.time;

        if (TryGetTrackedTarget(hit.collider, out int index))
        {
            TrackedEntity entity = trackedEntities[index];

            if (time > entity.nextVFXTimeStamp)
            {
                entity.nextVFXTimeStamp = Time.time + impactVFXInterval;
                trackedEntities[index] = entity;

                PlayImpactVFXAtPosition(hit.point);
            }
        }
        else
        {
            float nextVFXTimeStamp = Time.time + impactVFXInterval;
            Transform hitTransform = hit.transform;

            trackedEntities.Add(new TrackedEntity(hitTransform.gameObject, hitTransform, hit.collider, nextVFXTimeStamp));

            PlayImpactVFXAtPosition(hit.point);
        }
    }

    private void PlayImpactVFXAtPosition(Vector3 position)
    {
        OneShotVFX vfx = pool.Get(impactVFX);
        vfx.transform.position = position;
        vfx.gameObject.SetActive(true);
        vfx.PlayOneShot();
    }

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

    public void UpdateRenderingOnly(Vector3 position, Vector3 direction, float radius, float maxRange)
    {
        float distance = GetLaserDistance(position, direction, radius, maxRange);
        UpdateLaserRendering(position, direction, radius, distance);
    }

    public void UpdateLaser(Vector3 position, Vector3 direction, float radius, float maxRange)
    {
        if (source == null) throw new Exception($"Laser source is null, perhaps you forgot to call {nameof(SetLaserValues)}?");

        damageTimer += Time.deltaTime;

        float laserDistance = UpdateCollision(position, direction, radius, maxRange);
        UpdateLaserRendering(position, direction, radius, laserDistance);

        if (damageTimer > damageCooldown) damageTimer = 0f;
    }

    protected bool InLayerMask(GameObject hit, LayerMask layerMask)
    {
        return (layerMask & 1 << hit.layer) != 0;
    }

    protected virtual bool OnCollision(GameObject hit) => false;

    private float UpdateCollision(Vector3 position, Vector3 direction, float radius, float maxRange)
    {
        hits.Clear();

        int targetsPierced = 0;

        ContactFilter2D contactFilter = new ContactFilter2D() { layerMask = hitLayers | blockLayers, useLayerMask = true };
        Physics2D.CircleCast(position, radius, direction, contactFilter, hits, maxRange);

        for (int i = 0; i < hits.Count; i++)
        {
            GameObject hitObject = hits[i].collider.gameObject;

            if (hitObject == source) continue;

            if (InLayerMask(hitObject, blockLayers))
            {
                OnCollision(hitObject);
                return Vector2.Distance(position, hits[i].point);
            }

            if (InLayerMask(hitObject, hitLayers))
            {
                if (damageTimer > damageCooldown && OnCollision(hitObject))
                {
                    TryPlayImpactVFXAtTargetPoint(hits[i]);
                }

                targetsPierced += 1;

                if (targetsPierced > maxPierce)
                {
                    return Vector2.Distance(position, hits[i].point);
                }
            }
        }

        return maxRange;
    }

    private void UpdateLaserRendering(Vector3 position, Vector3 direction, float radius, float distance)
    {
        Vector3 endPosition = position + (direction * distance);
        float width = radius * 2;

        if (laserVFXinstance == null)
        {
            laserVFXinstance = pool.Get(laserVFX);
            laserVFXinstance.UpdateValues(position, endPosition, width);
            laserVFXinstance.gameObject.SetActive(true);
            laserVFXinstance.Play();
        }
        else
        {
            laserVFXinstance.UpdateValues(position, endPosition, width);
        }

        if ((playImpactVFX & PlayImpactVFXMode.End) != 0)
        {
            tipVFXinstance.transform.position = endPosition;

            float time = Time.time;

            if (time > tipVFXNextTimeStamp)
            {
                tipVFXinstance.Play();
                tipVFXNextTimeStamp = time + impactVFXInterval;
            }
        }
    }

    private float GetLaserDistance(Vector3 position, Vector3 direction, float radius, float maxRange)
    {
        hits.Clear();

        int targetsPierced = 0;

        ContactFilter2D contactFilter = new ContactFilter2D() { layerMask = hitLayers | blockLayers, useLayerMask = true };
        Physics2D.CircleCast(position, radius, direction, contactFilter, hits, maxRange);

        for (int i = 0; i < hits.Count; i++)
        {
            GameObject hitObject = hits[i].collider.gameObject;

            if (hitObject == source) continue;

            if (InLayerMask(hitObject, blockLayers))
            {
                return Vector2.Distance(position, hits[i].point);
            }

            if (InLayerMask(hitObject, hitLayers))
            {
                targetsPierced += 1;

                if (targetsPierced > maxPierce)
                {
                    return Vector2.Distance(position, hits[i].point);
                }
            }
        }

        return maxRange;
    }

    private void Awake()
    {
        transform.localScale = new Vector3(transform.localScale.x, 1f, transform.localScale.z);

        if ((playImpactVFX & PlayImpactVFXMode.End) != 0)
        {
            InstantiateParameters parameters = new InstantiateParameters() { scene = gameObject.scene };
            tipVFXinstance = Instantiate(impactVFX, parameters);
        }
    }

    private void OnDisable()
    {
        if (laserVFXinstance != null)
        {
            laserVFXinstance.Stop();
            laserVFXinstance = null;
        }
    }

    private void OnDestroy()
    {
        if (tipVFXinstance != null) Destroy(tipVFXinstance);
    }
}