using UnityEngine;

namespace Zeke.DamageSystem
{
    [CreateAssetMenu(fileName = "Settings", menuName = "Damage System/Damageable/Damageable Settings", order = 1)]
    public class DamageableSettings : ScriptableObject
    {
        [field: SerializeField] public float RegenInterval { get; private set; } = 1f;
    }
}