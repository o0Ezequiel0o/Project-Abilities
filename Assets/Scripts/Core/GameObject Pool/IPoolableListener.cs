namespace Zeke.PoolableGameObjects
{
    public interface IPoolableListener
    {
        public void OnReturnedToPool();

        public void OnRetrievedFromPool();
    }
}