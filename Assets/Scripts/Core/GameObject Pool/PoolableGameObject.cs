using System;
using UnityEngine;
using UnityEngine.Events;

namespace Zeke.PoolableGameObjects
{
    [DisallowMultipleComponent]
    public class PoolableGameObject : MonoBehaviour
    {
        [SerializeField] private UnityEvent onRetrieved;
        [SerializeField] private UnityEvent onReleased;

        public event Action<PoolableGameObject> OnRelease;
        public event Action<PoolableGameObject> OnDestroyed;

        public bool Ready => ready;

        private IPoolableGameObjectConfirmator[] confirmators;
        private IPoolableGameObjectListener[] listeners;

        private bool[] confirmatorStates;

        private bool destroyWhenReady;

        private int readyCount;
        private bool ready;

        public void OnRetrievedFromPool()
        {
            ready = false;
            readyCount = 0;

            for (int i = 0; i < confirmatorStates.Length; i++)
            {
                confirmatorStates[i] = false;
            }

            for (int i = 0; i < listeners.Length; i++)
            {
                listeners[i].OnRetrievedFromPool();
            }

            onRetrieved?.Invoke();
        }

        public void OnReleased()
        {
            for (int i = 0; i < listeners.Length; i++)
            {
                listeners[i].OnSentToPool();
            }

            onReleased?.Invoke();
        }

        public void OnPoolDestroyed()
        {
            if (ready) Destroy(gameObject);
            else destroyWhenReady = true;
        }

        public void Destroy() => Destroy(gameObject);

        private void Awake()
        {
            confirmators = GetComponentsInChildren<IPoolableGameObjectConfirmator>(true);
            listeners = GetComponentsInChildren<IPoolableGameObjectListener>(true);
            confirmatorStates = new bool[confirmators.Length];

            if (confirmators.Length == 0)
            {
                Debug.LogWarning($"[{nameof(PoolableGameObject)}] '{name}' has no {nameof(IPoolableGameObjectConfirmator)} components in its hierarchy and will never auto-release to the pool.", this);
            }

            for (int i = 0; i < confirmators.Length; i++)
            {
                confirmators[i].PoolableReady += OnPoolableReady;
                confirmators[i].PoolableBusy += OnPoolableBusy;
            }
        }

        private void OnPoolableReady(IPoolableGameObjectConfirmator confirmator)
        {
            UpdateConfirmatorState(confirmator, true);
        }

        private void OnPoolableBusy(IPoolableGameObjectConfirmator confirmator)
        {
            UpdateConfirmatorState(confirmator, false);
        }

        private void UpdateConfirmatorState(IPoolableGameObjectConfirmator confirmator, bool isReady)
        {
            int index = Array.IndexOf(confirmators, confirmator);
            if (index < 0 || confirmatorStates[index] == isReady) return;

            confirmatorStates[index] = isReady;
            readyCount += isReady ? 1 : -1;

            ready = readyCount == confirmators.Length;

            if (ready)
            {
                UpdateReadyState();
            }
        }

        private void UpdateReadyState()
        {
            if (destroyWhenReady)
            {
                Destroy(gameObject);
            }
            else
            {
                gameObject.SetActive(false);
                OnRelease?.Invoke(this);
            }
        }

        private void OnDestroy()
        {
            if (confirmators != null)
            {
                for (int i = 0; i < confirmators.Length; i++)
                {
                    confirmators[i].PoolableReady -= OnPoolableReady;
                    confirmators[i].PoolableBusy -= OnPoolableBusy;
                }
            }

            OnDestroyed?.Invoke(this);
        }
    }
}