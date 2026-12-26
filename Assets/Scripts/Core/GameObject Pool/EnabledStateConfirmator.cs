using System;
using UnityEngine;

namespace Zeke.PoolableGameObjects
{
    [RequireComponent(typeof(PoolableGameObject))]
    public class EnabledStateConfirmator : MonoBehaviour, IPoolableConfirmator
    {
        public event Action<IPoolableConfirmator> PoolableReady;
        public event Action<IPoolableConfirmator> PoolableBusy;

        public void OnEnable()
        {
            PoolableBusy?.Invoke(this);
        }

        public void OnDisable()
        {
            PoolableReady?.Invoke(this);
        }
    }
}