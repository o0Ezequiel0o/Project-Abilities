using System;
using UnityEngine;

namespace Zeke.PoolableGameObjects
{
    [RequireComponent(typeof(PoolableGameObject))]
    public class TrailPoolController : MonoBehaviour, IPoolableGameObjectConfirmator, IPoolableGameObjectListener
    {
        [SerializeField] private TrailRenderer trailRenderer;

        public event Action<IPoolableGameObjectConfirmator> PoolableReady;
        public event Action<IPoolableGameObjectConfirmator> PoolableBusy;

        private bool poolableReady = false;

        public void OnSentToPool() => poolableReady = true;
        public void OnRetrievedFromPool() => poolableReady = false;

        private void Reset()
        {
            trailRenderer = GetComponent<TrailRenderer>();
        }

        private void Update() => UpdateTrailRendererState();

        private void UpdateTrailRendererState()
        {
            if (!poolableReady && trailRenderer.positionCount == 0)
            {
                PoolableReady?.Invoke(this);
                poolableReady = true;
            }
            else if (poolableReady && trailRenderer.positionCount > 0)
            {
                PoolableBusy?.Invoke(this);
                poolableReady = false;
            }
        }
    }
}