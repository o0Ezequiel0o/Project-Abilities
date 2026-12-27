namespace Zeke.PoolableGameObjects
{
    public interface IPoolableListener
    {
        public void OnReleasedFromPool();

        public void OnRetrievedFromPool();
    }
}