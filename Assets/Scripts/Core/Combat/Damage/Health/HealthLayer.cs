using System;
using UnityEngine;
using Zeke.Stats;
using Zeke.UpgradeSystem;

namespace Zeke.DamageSystem
{
    [Serializable]
    public class HealthLayer : IUpgradable
    {
        [field: SerializeField] public Stat Max { get; private set; }
        [field: SerializeField] public Stat Regen { get; private set; }
        [field: SerializeField] public Stat HealingMultiplier { get; private set; }

        public HealthType Type { get; private set; }

        public virtual float Current
        {
            get;
            set
            {
                field = Mathf.Clamp(value, 0f, Max.Value);
            }
        }

        private IHealthBehaviour behaviour;

        public static HealthLayer Default
        {
            get
            {
                return new HealthLayer(
                    new Stat(0f, 0f, 0f, float.PositiveInfinity),
                    new Stat(0f, 0f, float.NegativeInfinity, float.PositiveInfinity),
                    new Stat(1f, 0f, float.NegativeInfinity, float.PositiveInfinity)
                    );
            }
        }

        public HealthLayer(Stat max, Stat regen, Stat healingMultiplier)
        {
            Max = max;
            Regen = regen;
            HealingMultiplier = healingMultiplier;
        }

        public HealthLayer(HealthLayer original)
        {
            Max = original.Max.Copy();
            Regen = original.Regen.Copy();
            HealingMultiplier = original.HealingMultiplier.Copy();
        }

        public void Add(HealthLayer other)
        {
            Max.ApplyFlatModifier(other.Max.Value);
            Regen.ApplyFlatModifier(other.Regen.Value);
            HealingMultiplier.ApplyFlatModifier(other.HealingMultiplier.Value);
        }

        public void Initialize(HealthType type, Damageable damageable, float startRatio)
        {
            Type = type;
            behaviour = type.CreateBehaviour();
            Max.OnValueChanged += SyncStat;
            Current = Max.Value * Mathf.Clamp01(startRatio);
            behaviour.Initialize(type, this, damageable);
        }

        public bool UpdateRegen(float delta) => behaviour.UpdateRegen(delta);

        internal float TakeDamage(float incomingDamage, bool lethal, out bool emptied)
        {
            emptied = false;

            if (incomingDamage <= 0f || Current <= 0f) return 0f;

            float minRemaining = lethal ? 0f : 0.01f;
            float maxAbsorbable = Mathf.Max(0f, Current - minRemaining);
            float damageTaken = Mathf.Min(incomingDamage, maxAbsorbable);

            if (damageTaken <= 0f) return 0f;

            Current -= damageTaken;
            emptied = Current <= 0f;

            return damageTaken;
        }

        internal float ReceiveHealing(float baseHealing)
        {
            if (baseHealing <= 0f) return 0f;

            float multiplier = HealingMultiplier.Value;

            if (multiplier <= 0f) return 0f;

            float missingHealth = Max.Value - Current;

            if (missingHealth <= 0f) return 0f;

            float actualHealed = Mathf.Min(baseHealing * multiplier, missingHealth);
            Current += actualHealed;

            return actualHealed;
        }

        void IUpgradable.Upgrade(int levels)
        {
            Max.Upgrade(levels);
            Regen.Upgrade(levels);
            HealingMultiplier.Upgrade(levels);
        }

        private void SyncStat(StatUpdate statUpdate)
        {
            float change = Max.Value - statUpdate.oldValue;

            if (change == 0f) return;

            if (change > 0f)
            {
                float healthRatio = statUpdate.oldValue > 0f
                    ? Mathf.Clamp01(Current / statUpdate.oldValue)
                    : 1f;

                Current += change * healthRatio;
            }
            else if (change < 0f && Current > Max.Value)
            {
                Current = Max.Value;
            }
        }
    }
}