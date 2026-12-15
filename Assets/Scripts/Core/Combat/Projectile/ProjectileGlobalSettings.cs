using UnityEngine;

namespace Zeke.Projectiles
{
    [CreateAssetMenu(fileName = "Projectile Global Settings", menuName = "Projectiles/Projectile Global Settings", order = 0)]
    public class ProjectileGlobalSettings : ScriptableObject
    {
        [field: SerializeField] public float LinecastRadiusThreshold { get; private set; }
    }
}