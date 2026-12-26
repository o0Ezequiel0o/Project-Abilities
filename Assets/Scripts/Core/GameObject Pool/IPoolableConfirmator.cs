using System;

namespace Zeke.PoolableGameObjects
{
    public interface IPoolableConfirmator
    {
        public event Action<IPoolableConfirmator> PoolableReady;
        public event Action<IPoolableConfirmator> PoolableBusy;
    }
}