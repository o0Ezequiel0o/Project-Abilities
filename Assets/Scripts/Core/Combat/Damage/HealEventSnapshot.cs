using System.Collections.Generic;
using UnityEngine;

namespace Zeke.DamageSystem
{
    public readonly struct HealEventSnapshot
    {
        // Context
        public readonly Damageable receiver;
        public readonly GameObject sourceUser;
        public readonly GameObject sourceObject;
        public readonly Vector2 direction;
        public readonly float procCoefficient;

        // Flags
        public readonly bool isHit;
        public readonly bool isRejected;

        // Data
        public readonly List<IProcSource> procChainBranch;

        // Damage
        public readonly float baseHealing;
        public readonly float healing;

        // Modifiers
        public readonly float flatAccumulator;
        public readonly float multiplier;

        // Results & State
        public readonly List<HealthHealedInfo> healthHealed;
        public readonly float totalHealthHealed;
        public readonly float overflowHealing;
        public readonly float uncappedHealing;

        public HealEventSnapshot(Damageable receiver, GameObject sourceUser, GameObject sourceObject, Vector2 direction, float procCoefficient, bool isHit,
            bool isRejected, List<IProcSource> procChainBranch, float baseHealing, float healing, float flatAccumulator, float multiplier,
            float totalHealthHealed, List<HealthHealedInfo> healthHealed)
        {
            this.receiver = receiver;
            this.sourceUser = sourceUser;
            this.sourceObject = sourceObject;
            this.direction = direction;
            this.procCoefficient = procCoefficient;
            this.isHit = isHit;
            this.isRejected = isRejected;
            this.procChainBranch = procChainBranch;
            this.baseHealing = baseHealing;
            this.healing = healing;
            this.flatAccumulator = flatAccumulator;
            this.multiplier = multiplier;
            this.totalHealthHealed = totalHealthHealed;
            this.healthHealed = healthHealed;

            overflowHealing = Mathf.Max(0f, healing - totalHealthHealed);
            uncappedHealing = totalHealthHealed + overflowHealing;
        }
    }
}