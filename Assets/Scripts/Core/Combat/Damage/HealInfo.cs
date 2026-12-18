using UnityEngine;

namespace Zeke.DamageSystem
{
    public readonly struct HealInfo
    {
        public readonly float baseHealing;
        public readonly float procCoefficient;

        public readonly bool hit;

        public readonly Vector3 direction;

        public readonly HealthType targetHealth;
        public readonly bool hasTargetHealth;

        public HealInfo(float baseHealing, float procCoefficient)
        {
            this.baseHealing = baseHealing;
            this.procCoefficient = procCoefficient;

            hit = true;
            direction = Vector3.zero;

            targetHealth = null;
            hasTargetHealth = false;
        }

        public HealInfo(float baseHealing, float procCoefficient, HealthType targetHealth)
        {
            this.baseHealing = baseHealing;
            this.procCoefficient = procCoefficient;

            hit = true;
            direction = Vector3.zero;

            this.targetHealth = targetHealth;
            hasTargetHealth = targetHealth != null;
        }
    }
}