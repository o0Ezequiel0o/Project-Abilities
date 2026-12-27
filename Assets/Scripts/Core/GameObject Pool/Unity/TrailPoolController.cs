using System;
using UnityEngine;

namespace Zeke.PoolableGameObjects
{
    [RequireComponent(typeof(PoolableGameObject))]
    public class TrailPoolController : MonoBehaviour, IPoolableConfirmator, IPoolableListener
    {
        [SerializeField] private TrailRenderer trailRenderer;

        public event Action<IPoolableConfirmator> PoolableReady;
        public event Action<IPoolableConfirmator> PoolableBusy;

        private bool poolableReady = false;
        private bool movedLastFrame = false;

        private Transform cachedTransform;
        private Vector3 lastPosition;

        private float finishTime = 0f;

        public void OnReleasedFromPool() { }

        public void OnRetrievedFromPool()
        {
            trailRenderer.Clear();
            poolableReady = false;
            lastPosition = cachedTransform.position;
            finishTime = Time.time + trailRenderer.time;
        }

        private void Reset()
        {
            trailRenderer = GetComponent<TrailRenderer>();
        }

        private void Awake()
        {
            cachedTransform = trailRenderer.transform;
        }

        private void Update()
        {
            Vector3 currentPosition = cachedTransform.position;

            movedLastFrame = lastPosition != currentPosition;

            if (movedLastFrame)
            {
                finishTime = Time.time + trailRenderer.time;
                lastPosition = currentPosition;
            }

            if (trailRenderer.isVisible)
            {
                UpdateTrailRendererVisibleState();
            }
            else
            {
                UpdateTrailRendererCulledState();
            }
        }

        private void UpdateTrailRendererVisibleState()
        {
            if (!poolableReady && trailRenderer.positionCount == 0)
            {
                MakeReady();
            }
            else if (poolableReady && trailRenderer.positionCount > 0)
            {
                MakeBusy();
            }
        }

        private void UpdateTrailRendererCulledState()
        {
            if (!poolableReady && Time.time >= finishTime)
            {
                trailRenderer.Clear();
                MakeReady();
            }
        }

        private void MakeReady()
        {
            poolableReady = true;
            PoolableReady?.Invoke(this);
        }

        private void MakeBusy()
        {
            poolableReady = false;
            PoolableBusy?.Invoke(this);
        }
    }
}