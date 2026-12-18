using UnityEngine;

namespace Zeke.DamageSystem
{
    [CreateAssetMenu(fileName = "Health Type", menuName = "Damage System/Damageable/New Health Type", order = 1)]
    public class HealthType : ScriptableObject
    {
        [field: SerializeField] public string Name { get; private set; }
        [field: SerializeField] public Color Color { get; private set; }
        [field: SerializeField] public int DamagePriority { get; private set; }
        [field: SerializeField] public bool CanHeal { get; private set; }
        [SerializeReference, SerializeReferenceDropdown] private IHealthBehaviour behaviour;

        public IHealthBehaviour CreateBehaviour() => behaviour.Create();
    }
}