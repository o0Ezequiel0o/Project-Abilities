using UnityEditor;
using Zeke.Projectiles;

namespace Zeke.VFX.Projectiles
{
    public static class ProjectileCollisionVFXContextMenu
    {
        [MenuItem("CONTEXT/Projectile/Add Collision Event")]
        private static void AddCollisionVFXToProjectile(MenuCommand command)
        {
            Projectile projectile = (Projectile)command.context;
            Undo.AddComponent<ProjectileCollisionVFX>(projectile.gameObject);
        }
    }
}