using Zeke.Projectiles;

namespace Zeke.VFX.Projectiles
{
    public class ProjectileCollisionVFX : ProjectileEventVFX
    {
        private void Awake()
        {
            projectile.OnCollisionEvent += PlayVFX;
        }

        private void PlayVFX(Projectile.CollisionInfo collisionInfo)
        {
            PlayVFX(collisionInfo.hit.point);
        }
    }
}