using Zeke.Projectiles;

namespace Zeke.SoundSystem.Projectiles
{
    public class ProjectileCollisionCue : ProjectileEventCue
    {
        private void Awake()
        {
            projectile.OnCollisionEvent += PlayCue;
        }

        private void PlayCue(Projectile.CollisionInfo collisionInfo)
        {
            PlayCue(collisionInfo.hit.point);
        }
    }
}