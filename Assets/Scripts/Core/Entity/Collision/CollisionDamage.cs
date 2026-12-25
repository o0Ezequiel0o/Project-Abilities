using System.Collections.Generic;
using UnityEngine;
using Zeke.DamageSystem;
using Zeke.Stats;
using Zeke.Tags;
using Zeke.UpgradeSystem;

namespace Zeke.Entities
{
    public class CollisionDamage : MonoBehaviour, IUpgradable
    {
        [SerializeField] private Stat damage;
        [SerializeField] private float armorPenetration = 0f;
        [SerializeField] private float procCoefficient = 0f;

        [Space]

        [SerializeField] private List<Tag> tags;

        public void DealDamage(GameObject target)
        {
            if (target.TryGetComponent(out Damageable damageable))
            {
                Vector2 direction = (transform.position - target.transform.position).normalized;
                DamageInfo damageInfo = new DamageInfo(damage.Value, armorPenetration, procCoefficient) { hit = true, direction = direction };

                damageable.DealDamage(damageInfo, new DamageableEventSource(gameObject, gameObject, tags));
            }
        }

        void IUpgradable.Upgrade(int levels)
        {
            damage.Upgrade(levels);
        }
    }
}