using UnityEngine;
using Zeke.Stats;

namespace Zeke.Abilities.Modules.Stats
{
    public abstract class GetStatStrategy
    {
        public abstract Stat GetStat(GameObject source);
    }
}