using System;
using UnityEngine;

namespace Zeke.PoolableGameObjects
{
    [RequireComponent(typeof(PoolableGameObject))]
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