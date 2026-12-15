using UnityEditor;
using Zeke.Projectiles;

namespace Zeke.VFX.Projectiles
{
    public static class ProjectileDespawnVFXContextMenu
    {
        [MenuItem("CONTEXT/Projectile/Add Despawn Event")]
        private static void AddCollisionVFXToProjectile(MenuCommand command)
        {
            Projectile projectile = (Projectile)command.context;
            Undo.AddComponent<ProjectileDespawnVFX>(projectile.gameObject);
        }
    }
}