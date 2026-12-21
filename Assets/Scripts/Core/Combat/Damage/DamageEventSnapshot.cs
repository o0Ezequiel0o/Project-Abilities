using System.Collections.Generic;
using UnityEngine;

namespace Zeke.DamageSystem
{
    public readonly struct DamageEventSnapshot
    {
        // Context
        public readonly Damageable receiver;
        public readonly GameObject sourceUser;
        public readonly GameObject sourceObject;
        public readonly Vector2 direction;
        public readonly float procCoefficient;

        // Flags
        public readonly bool isHit;
        public readonly bool isLethal;
        public readonly bool isRejected;

        // Data
        public readonly IReadOnlyList<IProcSource> procChainBranch;

        // Damage
        public readonly float baseDamage;
        public readonly float damage;

        // Modifiers
        public readonly float flatAccumulator;
        public readonly float multiplier;
        public readonly float armorPenetration;

        // Results & State
        public readonly List<DamageTakenInfo> damageTaken;
        public readonly float overflowDamage;
        public readonly float totalDamageDealt;
        public readonly float uncappedDamageDealt;

        // Output
        public readonly bool deathBlow;

        public DamageEventSnapshot(Damageable receiver, GameObject sourceUser, GameObject sourceObject, Vector2 direction, float procCoefficient, bool isHit,
            bool isLethal, bool isRejected, List<IProcSource> procChainBranch, float baseDamage, float damage, float flatAccumulator, float multiplier,
            float armorPenetration, List<DamageTakenInfo> damageTaken, bool deathBlow)
        {
            this.receiver = receiver;
            this.sourceUser = sourceUser;
            this.sourceObject = sourceObject;
            this.direction = direction;
            this.procCoefficient = procCoefficient;
            this.isHit = isHit;
            this.isLethal = isLethal;
            this.isRejected = isRejected;
            this.procChainBranch = procChainBranch;
            this.baseDamage = baseDamage;
            this.damage = damage;
            this.flatAccumulator = flatAccumulator;
            this.multiplier = multiplier;
            this.armorPenetration = armorPenetration;
            this.damageTaken = damageTaken;
            this.deathBlow = deathBlow;

            totalDamageDealt = 0f;

            for (int i = 0; i < damageTaken.Count; i++)
            {
                totalDamageDealt += damageTaken[i].damage;
            }

            overflowDamage = Mathf.Max(0f, damage - totalDamageDealt);
            uncappedDamageDealt = totalDamageDealt + overflowDamage;
        }
    }
}