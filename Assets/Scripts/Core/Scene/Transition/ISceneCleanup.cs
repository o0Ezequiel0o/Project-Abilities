using UnityEngine;

namespace Zeke.Scenes
{
    public interface ISceneCleanup
    {
        Awaitable CleanupBeforeUnloadAsync();
    }
}