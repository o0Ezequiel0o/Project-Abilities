using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using Zeke.Collections;
using Zeke.PoolableGameObjects;

namespace Zeke.Projectiles
{
    public abstract class Projectile : MonoBehaviour, IPoolableConfirmator, IPoolableListener
    {
        [Header("Dependency")]
        [SerializeField] private ProjectileGlobalSettings globalSettings;

        [Header("Collision")]
        [SerializeField, Min(0.0001f)] private float hitRadius;
        [SerializeField] private float tipDistance;

        [Space]

        [SerializeField] private Color gizmosColor = Color.white;

        [Space]

        [SerializeField] protected LayerMask hitLayer;
        [SerializeField] protected LayerMask blockLayer;

        [Header("Events")]
        [field: SerializeField] public UnityEvent<Projectile> OnDespawn { get; private set; }
        [field: SerializeField] public UnityEvent<Projectile> OnLaunched { get; private set; }
        [field: SerializeField] public UnityEvent<Projectile> OnLifetimeEnded { get; private set; }

        public float Speed { get; set; }
        public float MaxRange { get; set; }

        public float Radius => hitRadius;

        public Vector3 CurrentPosition => currentPosition;
        public Vector3 PreviousPosition => lastPosition;

        public event Action<CollisionInfo> OnCollisionEvent;

        public virtual Vector3 Direction { get; protected set; }
        public Vector3 TipPosition => transform.position + TipDistance;

        public event Action<IPoolableConfirmator> PoolableReady;
        public event Action<IPoolableConfirmator> PoolableBusy;

        protected readonly IndexedMap<GameObject, IProjectileTrigger> objectsNotExited = new IndexedMap<GameObject, IProjectileTrigger>();

        protected Vector3 TipDistance => transform.up * tipDistance;

        protected Vector3 lastPosition;
        protected Vector3 currentPosition;

        protected float distanceTravelled = 0f;

        private DespawnState despawnState = DespawnState.Active;
        private bool stopLoopingHits = false;

        private readonly List<RaycastHit2D> hits = new List<RaycastHit2D>();

        private LayerMask CollideLayers => hitLayer | blockLayer;

        public readonly struct CollisionInfo
        {
            public readonly LayerMask hitLayer;
            public readonly GameObject gameObject;
            public readonly Transform transform;
            public readonly RaycastHit2D hit;

            public CollisionInfo(RaycastHit2D hit)
            {
                this.hit = hit;
                transform = hit.transform;
                gameObject = transform.gameObject;
                hitLayer = 1 << gameObject.layer;
            }
        }

        private enum DespawnState { Active, Pending, Despawning, Despawned }

        void IPoolableListener.OnReleasedFromPool() => OnPoolableReleased();
        void IPoolableListener.OnRetrievedFromPool() => OnPoolableRetrieved();

        public void Despawn()
        {
            if (despawnState != DespawnState.Active) return;

            StopLoopingHits();
            despawnState = DespawnState.Pending;
        }

        public void Teleport(Vector3 newPosition)
        {
            transform.position = newPosition;
            lastPosition = TipPosition;
            currentPosition = TipPosition;
        }

        public void CancelDespawn()
        {
            if (despawnState == DespawnState.Pending)
            {
                despawnState = DespawnState.Active;
            }
        }

        protected virtual void OnPoolableRetrieved()
        {
            Speed = 0f;
            MaxRange = 0f;
            distanceTravelled = 0f;

            stopLoopingHits = false;
            despawnState = DespawnState.Active;

            objectsNotExited.Clear();
        }

        protected virtual void OnPoolableReleased() { }

        protected virtual bool OnCollision(RaycastHit2D hit) => true;

        protected virtual void OnDespawned() => PoolableReady?.Invoke(this);
        protected virtual void OnMaxDistanceReached()
        {
            OnLifetimeEnded?.Invoke(this);
            Despawn();
        }

        protected virtual void OnLaunch(Vector3 startPosition, float speed, Vector2 direction, float maxRange) { }

        protected virtual void OnDestroy()
        {
            if (despawnState == DespawnState.Despawning || despawnState == DespawnState.Despawned) return;

            despawnState = DespawnState.Despawning;
            TriggerAllProjectilesExit();
            OnDespawn?.Invoke(this);
            despawnState = DespawnState.Despawned;
        }

        protected void InvokePoolableReady() => PoolableReady?.Invoke(this);
        protected void InvokePoolableBusy() => PoolableBusy?.Invoke(this);

        protected void LaunchProjectile(Vector3 position, float speed, Vector2 direction, float maxRange)
        {
            Speed = speed;
            MaxRange = maxRange;
            Direction = direction;

            ResetPositionAndRotation(position, GetRotation(direction));
            OnLaunch(position, speed, direction, maxRange);
            OnLaunched?.Invoke(this);
        }

        protected bool InLayerMask(GameObject hit, LayerMask layerMask) => (layerMask & 1 << hit.layer) != 0;

        protected void TeleportToHitPoint(Vector3 hitPoint)
        {
            SetPosition(hitPoint - (hitRadius + tipDistance) * Direction);
        }

        protected void Move(Vector3 direction, float step)
        {
            transform.position += step * direction;
        }

        protected virtual void UpdateMovement()
        {
            lastPosition = TipPosition;

            Move(Direction, Speed * Time.deltaTime);

            currentPosition = TipPosition;
            distanceTravelled += Vector3.Distance(lastPosition, currentPosition);

            if (distanceTravelled > MaxRange)
            {
                Move(-Direction, distanceTravelled - MaxRange);
                currentPosition = TipPosition;
                OnMaxDistanceReached();
            }
        }

        protected void SetPosition(Vector3 position)
        {
            transform.position = position;
        }

        private void ProcessDespawn()
        {
            if (despawnState != DespawnState.Pending) return;

            despawnState = DespawnState.Despawning;

            TriggerAllProjectilesExit();
            OnDespawn?.Invoke(this);
            OnDespawned();

            if (despawnState == DespawnState.Despawning)
            {
                despawnState = DespawnState.Despawned;
            }
        }

        protected virtual void Update()
        {
            UpdateMovement();
            UpdateCollision();
        }

        protected float GetRotation(Vector2 direction)
        {
            return Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;
        }

        protected Quaternion GetRotationQuaternion(Vector2 direction)
        {
            return Quaternion.Euler(0f, 0f, GetRotation(direction));
        }

        protected void StopLoopingHits()
        {
            stopLoopingHits = true;
        }

        protected List<RaycastHit2D> GetAllHitsUnfiltered()
        {
            return hits;
        }

        private void UpdateCollision()
        {
            hits.Clear();
            DynamicCast();
            CheckColliderExitedProjectile();
            CheckCollidersEnteredProjectile();

            if (despawnState == DespawnState.Pending)
            {
                ProcessDespawn();
            }
        }

        private void DynamicCast()
        {
            ContactFilter2D contactFilter = new ContactFilter2D() { layerMask = CollideLayers, useTriggers = true, useLayerMask = true };

            if (Radius > globalSettings.LinecastRadiusThreshold)
            {
                Vector3 lastPositionCenter = GetCircleCastCenterPosition(lastPosition);
                Vector3 currentPositionCenter = GetCircleCastCenterPosition(currentPosition);

                Physics2D.CircleCast(lastPositionCenter, hitRadius, Direction, contactFilter, hits, Vector3.Distance(lastPositionCenter, currentPositionCenter));
            }
            else
            {
                Physics2D.Linecast(lastPosition, currentPosition, contactFilter, hits);
            }
        }

        private void TriggerAllProjectilesExit()
        {
            for (int i = objectsNotExited.Count - 1; i >= 0; i--)
            {
                if (objectsNotExited.TryGetValueByIndex(i, out IProjectileTrigger projectileDetector))
                {
                    projectileDetector?.Exit(this);
                }
            }
        }

        private void CheckColliderExitedProjectile()
        {
            for (int i = objectsNotExited.Count - 1; i >= 0; i--)
            {
                if (objectsNotExited.TryGetValueByIndex(i, out GameObject trackedObject, out IProjectileTrigger projectileTrigger) && !InHits(trackedObject))
                {
                    projectileTrigger?.Exit(this);
                    objectsNotExited.RemoveAt(i);
                }
            }
        }

        private void CheckCollidersEnteredProjectile()
        {
            stopLoopingHits = false;

            for (int i = 0; i < hits.Count; i++)
            {
                Collider2D hitCollider = hits[i].collider;
                GameObject objectHit = hitCollider.gameObject;

                if (!hitCollider.isTrigger && OnCollision(hits[i]))
                {
                    OnCollisionEvent?.Invoke(new CollisionInfo(hits[i]));
                }

                if (stopLoopingHits) return;

                if (!objectsNotExited.Contains(objectHit))
                {
                    IProjectileTrigger trigger = objectHit.GetComponent<IProjectileTrigger>();
                    objectsNotExited.Add(objectHit, trigger);
                    trigger?.Enter(this);
                }
            }
        }

        private bool InHits(GameObject gameObject)
        {
            for (int i = 0; i < hits.Count; i++)
            {
                if (hits[i].collider.gameObject == gameObject)
                {
                    return true;
                }
            }

            return false;
        }
        private Vector3 GetCircleCastCenterPosition(Vector3 position)
        {
            return position - (transform.up * hitRadius);
        }

        private void ResetPositionAndRotation(Vector3 position, float rotation)
        {
            transform.SetPositionAndRotation(position, Quaternion.Euler(0, 0, rotation));
            lastPosition = TipPosition;
            currentPosition = TipPosition;
            distanceTravelled = 0f;
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = gizmosColor;
            Gizmos.DrawWireSphere(GetCircleCastCenterPosition(TipPosition), hitRadius);
        }
    }
}