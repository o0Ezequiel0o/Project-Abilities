using UnityEngine;
using VContainer;

namespace Zeke.Abilities.Modules.Summoning
{
    public abstract class SummonModule
    {
        public virtual void Inject(IObjectResolver resolver)
        {
            resolver.Inject(this);
        }

        public abstract void OnSummonSpawn(GameObject summon, GameObject source);

        public abstract void OnDestroy(GameObject summon, GameObject source);

        public virtual void Upgrade(int levels) { }
    }
}