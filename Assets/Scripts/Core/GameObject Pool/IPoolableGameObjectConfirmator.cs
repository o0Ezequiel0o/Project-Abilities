using System;

namespace Zeke.PoolableGameObjects
{
    public interface IPoolableGameObjectConfirmator
    {
        public event Action<IPoolableGameObjectConfirmator> PoolableReady;
        public event Action<IPoolableGameObjectConfirmator> PoolableBusy;
    }
}