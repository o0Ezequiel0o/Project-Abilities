using System.Collections.Generic;
using UnityEngine;
using Zeke.TeamSystem;
using Zeke.DamageSystem;
using Zeke.Tags;

namespace Zeke.Projectiles
{
    public class MissileItemProjectile : MissileBase
    {
        private List<IProcSource> ProcChainCopy => new List<IProcSource>(procChain);
        private readonly List<IProcSource> procChain = new List<IProcSource>();

        public void Launch(Vector3 position, float speed, Vector2 direction, float maxRange, DamageData damageData, float knockback, int pierce, GameObject source, Teams team, List<IProcSource> procChain)
        {
            this.procChain.AddRange(procChain);
            LaunchDamage(position, speed, direction, maxRange, damageData, knockback, pierce, source, team);
        }
        
        protected override void OnPoolableRetrieved()
        {
            base.OnPoolableRetrieved();
            procChain.Clear();
        }

        protected override void Hit(GameObject receiver)
        {
            bool damageRejected = false;

            if (receiver.TryGetComponent(out Damageable damageable))
            {
                DamageInfo damageInfo = new DamageInfo(Damage, armorPenetration, procCoefficient)
                {
                    direction = GetHitDirection(receiver)
                };

                damageRejected = damageable.DealDamage(damageInfo, new DamageableEventSource(SourceUser, gameObject, Tag.None), ProcChainCopy).IsRejected;
            }

            if (!damageRejected)
            {
                ApplyKnockback(receiver, Direction);
            }

            OnHit(receiver);
        }
    }
}