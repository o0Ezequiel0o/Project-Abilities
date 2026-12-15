using Zeke.Projectiles;

namespace Zeke.VFX.Projectiles
{
    public class ProjectileDespawnVFX : ProjectileEventVFX
    {
        private void Awake()
        {
            projectile.OnDespawn.AddListener(PlayVFX);
        }

        private void PlayVFX(Projectile projectile)
        {
            PlayVFX(projectile.TipPosition);
        }
    }
}