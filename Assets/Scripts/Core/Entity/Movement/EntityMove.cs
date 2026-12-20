using UnityEngine;
using Zeke.Stats;
using Zeke.UpgradeSystem;

namespace Zeke.Entities
{
    public class EntityMove : MonoBehaviour, IUpgradable
    {
        [Header("Dependency")]
        [SerializeField] protected EntityPhysics physics;

        [Header("Settings")]
        [field: SerializeField] public Stat MoveSpeed { get; private set; }
        [SerializeField] private float accelerationRatio = 3f;
        [SerializeField] private float brakingRatio = 2f;

        public Vector2 MoveDirection => moveDirection;
        public Vector2 Velocity => physics.Velocity;

        private Vector2 desiredMoveDirection = Vector2.zero;
        private Vector2 moveDirection = Vector2.zero;

        public void MoveTowards(Vector2 desiredDirection)
        {
            desiredMoveDirection = desiredDirection.normalized;
        }

        public void StopMoving()
        {
            desiredMoveDirection = Vector2.zero;
        }

        public virtual void FixedUpdate()
        {
            physics.AddMoveForce(GetForceForDesiredMoveSpeed(MoveSpeed.Value * desiredMoveDirection));
            moveDirection = desiredMoveDirection;
        }

        public virtual void Upgrade(int levels)
        {
            MoveSpeed.Upgrade(levels);
        }

        protected virtual void Reset()
        {
            physics = GetComponentInChildren<EntityPhysics>();
        }

        private Vector2 GetForceForDesiredMoveSpeed(Vector2 desiredVelocity)
        {
            Vector2 current = physics.MoveForces;

            Vector2 clampedCurrent = Vector2.ClampMagnitude(current, MoveSpeed.Value);
            Vector2 overflowCorrection = clampedCurrent - current;

            bool isAccelerating = desiredVelocity.sqrMagnitude > 0f;
            float ratio = isAccelerating ? accelerationRatio : brakingRatio;
            float maxStep = MoveSpeed.Value * ratio * Time.fixedDeltaTime;

            Vector2 next = Vector2.MoveTowards(clampedCurrent, desiredVelocity, maxStep);
            return overflowCorrection + (next - clampedCurrent);
        }
    }
}