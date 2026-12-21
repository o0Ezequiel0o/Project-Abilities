using UnityEngine;
using Zeke.DamageSystem;

namespace Zeke.Entities
{
    [DisallowMultipleComponent]
    public class DestroyOnDeath : MonoBehaviour
    {
        private void Awake()
        {
            if (TryGetComponent(out Damageable damageable))
            {
                damageable.onDeath.Subscribe(Destroy);
            }
        }

        private void Destroy(IKillEvent _)
        {
            Destroy(gameObject);
        }
    }
}