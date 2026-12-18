using System;
using UnityEngine;
using Zeke.Stats;

namespace Zeke.DamageSystem
{
    [Serializable]
    public class Health
    {
        [field: SerializeField] public Stat Max { get; private set; }
        [field: SerializeField] public Stat Regen { get; private set; }
        [field: SerializeField] public Stat HealingMultiplier { get; private set; }

        public HealthType Type { get; private set; }

        public virtual float Current
        {
            get => current;
            set
            {
                current = Mathf.Clamp(value, 0f, Max.Value);
            }
        }

        public event Action CurrentUpdated;

        private IHealthBehaviour behaviour;
        private float current = 0f;

        public static Health Default
        {
            get
            {
                return new Health(
                    new Stat(0f, 0f, 0f, float.PositiveInfinity),
                    new Stat(0f, 0f, float.NegativeInfinity, float.PositiveInfinity),
                    new Stat(1f, 0f, float.NegativeInfinity, float.PositiveInfinity)
                    );
            }
        }

        public Health(Stat max, Stat regen, Stat healingMultiplier)
        {
            Max = max;
            Regen = regen;
            HealingMultiplier = healingMultiplier;
        }

        public Health(Health original)
        {
            Max = original.Max.DeepCopy();
            Regen = original.Regen.DeepCopy();
            HealingMultiplier = original.HealingMultiplier.DeepCopy();
        }

        public void Add(Health other)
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
            current = Max.Value * Mathf.Clamp01(startRatio);
            behaviour.Initialize(type, this, damageable);
        }

        public bool UpdateRegen(float delta)
        {
            bool updated = behaviour.UpdateRegen(delta);
            if (updated) CurrentUpdated?.Invoke();
            return updated;
        }

        public void Upgrade(int levels)
        {
            Max.Upgrade(levels);
            Regen.Upgrade(levels);
        }

        private void SyncStat(Stat.StatUpdate statUpdate)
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
            else if (change < 0f && current > Max.Value)
            {
                current = Max.Value;
            }
        }
    }

    public interface IHealthBehaviour
    {
        public IHealthBehaviour Create();

        public void Initialize(HealthType type, Health health, Damageable damageable);

        public bool UpdateRegen(float delta);
    }
}