using UnityEngine;
using Zeke.Stats;
using Zeke.UpgradeSystem;

namespace Zeke.Entities
{
    public abstract class EntityAim : MonoBehaviour, IUpgradable
    {
        [Header("Settings")]
        [field: SerializeField] public Stat RotationSpeed { get; private set; }

        public abstract Vector2 AimDirection { get; }

        private Vector2 desiredAimDirection = Vector2.up;

        public void AimTowards(Vector2 desiredDirection)
        {
            desiredAimDirection = desiredDirection;
        }

        public void StopAiming()
        {
            desiredAimDirection = AimDirection;
        }

        public virtual void Upgrade(int levels)
        {
            RotationSpeed.Upgrade(levels);
        }

        private void FixedUpdate()
        {
            float desiredRotation = (Mathf.Atan2(desiredAimDirection.y, desiredAimDirection.x) * Mathf.Rad2Deg) - 90f;
            UpdateRotationInternal(desiredRotation, RotationSpeed.Value * Time.fixedDeltaTime);
        }

        protected abstract void UpdateRotationInternal(float desiredRotation, float step);
    }
}