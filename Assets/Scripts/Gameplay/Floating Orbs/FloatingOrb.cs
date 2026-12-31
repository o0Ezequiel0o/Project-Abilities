using System;
using UnityEngine;
using Zeke.PoolableGameObjects;

namespace Zeke.FloatingOrbs
{
    public class FloatingOrb : MonoBehaviour, IPoolableListener
    {
        [SerializeField] private float speed = 5f;
        [SerializeField] private float acceleration = 1f;
        [SerializeField] private float distanceTreshold = 0.1f;

        [SerializeField] private DespawnAction despawn;

        private float currentSpeed;

        private Transform target;
        private Action<TargetReachedContext> onTargetReached;

        private Transform cachedTransform;

        public void Launch(Transform target, Action<TargetReachedContext> onTargetReached)
        {
            this.target = target;
            this.onTargetReached = onTargetReached;

            currentSpeed = speed;
        }

        void IPoolableListener.OnReleasedToPool()
        {
            target = null;
            onTargetReached = null;
        }

        void IPoolableListener.OnRetrievedFromPool() { }

        private void Awake()
        {
            cachedTransform = transform;
        }

        private void Update()
        {
            if (target == null)
            {
                Despawn();
            }
            else
            {
                Follow();
            }
        }

        private void Despawn()
        {
            switch (despawn)
            {
                case DespawnAction.Destroy:
                    Destroy(gameObject);
                    break;
                case DespawnAction.Disable:
                    gameObject.SetActive(false);
                    break;
                default:
                    break;
            }
        }

        private void Follow()
        {
            Vector3 position = cachedTransform.position;
            Vector3 targetPosition = target.position;

            float step = currentSpeed * Time.deltaTime;

            cachedTransform.position = Vector3.MoveTowards(position, targetPosition, step);

            currentSpeed += acceleration * Time.deltaTime;

            if (Vector3.Distance(cachedTransform.position, targetPosition) < distanceTreshold)
            {
                TargetReachedContext ctx = new TargetReachedContext(target, this);
                onTargetReached?.Invoke(ctx);
                Despawn();
            }
        }
    }
}