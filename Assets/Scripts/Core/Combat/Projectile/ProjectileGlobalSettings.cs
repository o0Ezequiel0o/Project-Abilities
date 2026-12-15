using UnityEngine;

namespace Zeke.Projectiles
{
    public class ProjectileGlobalSettings : ScriptableObject
    {
        [field: SerializeField] public float LinecastRadiusThreshold { get; private set; }
    }
}