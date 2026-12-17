using Zeke.Projectiles;

namespace Zeke.VFX.Projectiles
{
    public class ProjectileLifetimeEndVFX : ProjectileEventVFX
    {
        private void Awake()
        {
            projectile.OnLifetimeEnded.AddListener(PlayVFX);
        }

        private void PlayVFX(Projectile projectile)
        {
            PlayVFX(projectile.TipPosition);
        }
    }
}