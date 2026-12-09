using System;

namespace Zeke.Abilities.Modules.Stats
{
    [Serializable]
    public abstract class GetStatStrategyData
    {
        public abstract string Key { get; }

        public abstract GetStatStrategy CreateStatStrategy();
    }
}