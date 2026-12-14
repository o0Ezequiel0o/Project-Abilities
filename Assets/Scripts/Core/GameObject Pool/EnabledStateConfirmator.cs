using System;
using UnityEngine;

namespace Zeke.PoolableGameObjects
{
    public class EnabledStateConfirmator : MonoBehaviour, IPoolableGameObjectConfirmator
    {
        public event Action<IPoolableGameObjectConfirmator> PoolableReady;
        public event Action<IPoolableGameObjectConfirmator> PoolableBusy;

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