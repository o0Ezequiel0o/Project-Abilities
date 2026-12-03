using UnityEngine;
using VContainer;

namespace Zeke.Abilities.Modules.Projectiles
{
    public abstract class FireProjectileType
    {
        public virtual void Inject(IObjectResolver resolver)
        {
            resolver.Inject(this);
        }

        public abstract bool CanLaunchProjectile();

        public abstract void LaunchProjectile(Vector3 position, Vector3 direction, float speed, float maxRange, GameObject source);

        public abstract void Upgrade(int levels);

        public abstract void Destroy();
    }
}