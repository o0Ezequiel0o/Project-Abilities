using System.Collections.Generic;
using UnityEngine;
using VContainer;
using Zeke.DamageSystem;
using Zeke.Tags;
using Zeke.TeamSystem;

namespace Zeke.Projectiles
{
    public abstract class DamageProjectileBase : Projectile
    {
        [Header("Ally Interaction")]
        [SerializeField] protected bool allyCollision = false;
        [SerializeField] private bool allyDamage = false;

        [Space]

        [SerializeField] private List<Tag> tags;

        public float Damage { get; protected set; }

        public GameObject SourceUser { get; protected set; }
        public Teams Team { get; private set; } = Teams.IgnoreTeam;

        protected bool AllyDamage => allyDamage && allyCollision;

        protected float armorPenetration = 0f;
        protected float procCoefficient = 1f;

        protected float knockback = 0f;
        protected int pierce = 0;
        protected int currentHits = 0;

        protected TeamManager teamManager;

        [Inject]
        public void Construct(TeamManager teamManager)
        {
            this.teamManager = teamManager;
        }

        protected override void OnPoolableRetrieved()
        {
            base.OnPoolableRetrieved();
            Damage = 0f;
            SourceUser = null;
            Team = Teams.IgnoreTeam;

            currentHits = 0;
            pierce = 0;
        }

        protected void LaunchDamage(Vector3 position, float speed, Vector2 direction, float maxRange, DamageData damageData, float knockback, int pierce, GameObject source, Teams team)
        {
            Team = team;
            SourceUser = source;
            Damage = damageData.damage;
            armorPenetration = damageData.armorPenetration;
            procCoefficient = damageData.procCoefficient;

            this.pierce = pierce;
            this.knockback = knockback;

            LaunchProjectile(position, speed, direction, maxRange);
            OnLaunch(position, speed, direction, maxRange, damageData, knockback, pierce, source, team);
        }

        protected sealed override void OnLaunch(Vector3 startPosition, float speed, Vector2 direction, float maxRange) { }

        protected virtual void OnLaunch(Vector3 position, float speed, Vector2 direction, float maxRange, DamageData damageData, float knockback, int pierce, GameObject source, Teams team) { }

        protected virtual void OnHit(GameObject receiver) { }

        protected virtual void Hit(GameObject receiver)
        {
            bool damageRejected = DealDamage(receiver);

            if (!damageRejected)
            {
                ApplyKnockback(receiver, Direction);
            }

            OnHit(receiver);
        }

        protected virtual void OnPierceDepleted(RaycastHit2D hit)
        {
            TeleportToHitPoint(hit.point);
            Despawn();
        }

        protected override bool OnCollision(RaycastHit2D hit)
        {
            GameObject receiver = hit.collider.gameObject;

            if (receiver == SourceUser) return false;
            if (objectsNotExited.Contains(hit.collider.gameObject)) return false;

            bool IsAlly() => teamManager.IsAlly(Team, receiver);

            if (teamManager.IsEnemy(Team, receiver) || (IsAlly() && AllyDamage))
            {
                Hit(receiver);
            }
            else if (!allyCollision && IsAlly())
            {
                return false;
            }

            UpdatePiercing(hit);
            return true;
        }

        protected void UpdatePiercing(RaycastHit2D hit)
        {
            currentHits += 1;

            if (pierce >= 0 && currentHits > pierce)
            {
                OnPierceDepleted(hit);
            }
        }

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