namespace Zeke.PoolableGameObjects
{
    public interface IPoolableListener
    {
        public void OnReleasedToPool();

        public void OnRetrievedFromPool();
    }
}