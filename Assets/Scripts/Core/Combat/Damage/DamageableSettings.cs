using UnityEngine;

namespace Zeke.DamageSystem
{
    [CreateAssetMenu(fileName = "Settings", menuName = "Damage System/Damageable/Damageable Settings", order = 1)]
    public class DamageableSettings : ScriptableObject
    {
        [Tooltip("The default health type, all entities must have this and it's used for the entity's life/death cycle.")]
        [field: SerializeField] public HealthType Health { get; private set; }
        [field: SerializeField] public float RegenInterval { get; private set; } = 1f;
    }
}