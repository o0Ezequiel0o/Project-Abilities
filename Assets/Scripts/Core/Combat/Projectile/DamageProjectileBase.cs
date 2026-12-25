using UnityEngine;
using Zeke.TeamSystem;
using Zeke.DamageSystem;
using System.Collections.Generic;
using Zeke.Tags;

namespace Zeke.Projectiles
{
    public abstract class DamageProjectileBase : Projectile
    {
        [SerializeField] private List<Tag> tags;

        public float Damage { get; protected set; }

        public GameObject SourceUser { get; protected set; }
        public Teams Team { get; private set; } = Teams.IgnoreTeam;

        protected float armorPenetration = 0f;
        protected float procCoefficient = 1f;

        protected float knockback = 0f;

        public override void OnRetrievedFromPool()
        {
            base.OnRetrievedFromPool();
            Damage = 0f;
            SourceUser = null;
            Team = Teams.IgnoreTeam;
        }

        public void Launch(Vector3 position, float speed, Vector2 direction, float maxRange, DamageData damageData, float knockback, GameObject source, Teams team)
        {
            Team = team;
            SourceUser = source;
            Damage = damageData.damage;
            armorPenetration = damageData.armorPenetration;
            procCoefficient = damageData.procCoefficient;

            this.knockback = knockback;

            Launch(position, speed, direction, maxRange);
            OnLaunch(position, speed, direction, maxRange, damageData, knockback, source, team);
        }

        protected sealed override void OnLaunch(Vector3 startPosition, float speed, Vector2 direction, float maxRange)
        {
            base.OnLaunch(startPosition, speed, direction, maxRange);
        }

        protected virtual void OnLaunch(Vector3 position, float speed, Vector2 direction, float maxRange, DamageData damageData, float knockback, GameObject source, Teams team) { }

        protected bool DealDamage(GameObject receiver)
        {
            if (receiver.TryGetComponent(out Damageable damageable))
            {
                DamageInfo damageInfo = new DamageInfo(Damage, armorPenetration, procCoefficient)
                {
                    direction = GetHitDirection(receiver),
                };

                IDamageEventResult damageEvent = damageable.DealDamage(damageInfo, new DamageableEventSource(SourceUser, gameObject, tags));
                return damageEvent.IsRejected;
            }

            return true;
        }

        protected void ApplyKnockback(GameObject receiver, Vector2 direction)
        {
            if (knockback != 0f && receiver.TryGetComponent(out Physics physics))
            {
                physics.AddForce(knockback, direction);
            }
        }

        protected Vector2 GetHitDirection(GameObject receiver)
        {
            return (receiver.transform.position - lastPosition).normalized;
        }
    }
}