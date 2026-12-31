using UnityEngine;

namespace Zeke.FloatingOrbs
{
    public readonly struct TargetReachedContext
    {
        public readonly Transform target;
        public readonly FloatingOrb orb;

        public TargetReachedContext(Transform target, FloatingOrb orb)
        {
            this.target = target;
            this.orb = orb;
        }
    }
}