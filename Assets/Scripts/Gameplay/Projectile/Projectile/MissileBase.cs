using System;
using UnityEngine;

namespace Zeke.Projectiles
{
    public class MissileBase : DamageProjectileBase
    {
        [Header("Missile Settings")]
        [SerializeField] protected float turnSpeed;

        [Space]

        [SerializeField] protected LayerMask seekTargetLayer;
        [SerializeField] protected float findTargetRange;

        private bool HasTarget => target != null && target.gameObject.activeInHierarchy;

        private Transform target;

        private Predicate<GameObject> filter;

        public override Vector3 Direction
        {
            get
            {
                return transform.up;
            }

            protected set
            {
                transform.rotation = GetRotationQuaternion(value);
            }
        }

        protected override void OnPoolableRetrieved()
        {
            base.OnPoolableRetrieved();
            target = null;
        }

        public void SetTarget(Transform newTarget)
        {
            target = newTarget;
        }

        protected override void Update()
        {
            UpdateMissileSeeking();
            base.Update();
        }

        protected override void UpdateMovement()
        {
            UpdateMissileSteering();
            base.UpdateMovement();
        }

        private void UpdateMissileSeeking()
        {
            if (HasTarget) return;
            filter ??= target => teamManager.IsEnemy(SourceUser, target);
            SetTarget(TargetAwareness.GetClosestTargetToDirection(TipPosition, Direction, findTargetRange, seekTargetLayer, blockLayer, filter));
        }

        private void UpdateMissileSteering()
        {
            if (!HasTarget) return;

            float angularStep = turnSpeed * Time.deltaTime;
            float targetAngle = GetRotation((target.position - transform.position).normalized);

            float angle = Mathf.MoveTowardsAngle(transform.eulerAngles.z, targetAngle, angularStep);
            transform.rotation = Quaternion.Euler(0f, 0f, angle);
        }
    }
}