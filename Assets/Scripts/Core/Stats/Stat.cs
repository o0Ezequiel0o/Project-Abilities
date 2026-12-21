using System;
using System.Collections.Generic;
using UnityEngine;
using Zeke.UpgradeSystem;

namespace Zeke.Stats
{
    [Serializable]
    public class Stat : IUpgradable, ISerializationCallbackReceiver
    {
        [SerializeField] private float baseValue = 1f;
        [SerializeField] private float increase = 0f;
        [SerializeField] private Limits valueLimits;

        public static Stat Zero => new(0f, 0f, 0f, 0f);

        public float Value
        {
            get
            {
                if (isDirty) RecalculateValues();
                return cachedValue;
            }
        }

        public float ValueWithoutDerived
        {
            get
            {
                if (isDirty) RecalculateValues();
                return cachedValueWithoutDerived;
            }
        }

        public int ValueInt => Mathf.FloorToInt(Value);
        public float ExtraValue => Value - ScaledBaseValue;
        public float Increase => increase;
        public int Level { get; private set; } = 1;

        public event Action OnClear;

        /// <summary>When you want to read the real value of a stat.</summary>
        public event Action<StatUpdate> OnValueChanged;

        /// <summary>When you update a Derived value to avoid circular dependency (like a stat scaling based on another). Does not calculate other derived values.</summary>
        public event Action<StatUpdate> OnNonDerivedValueChanged;

        private float standardFlatModifier;
        private float derivedFlatModifier;

        private float standardMultiplier = 1f;
        private float derivedMultiplier = 1f;

        private float cachedValue;
        private float cachedValueWithoutDerived;
        private bool isDirty = true;

        private float ScaledBaseValue => baseValue + (increase * (Level - 1));

        private readonly List<StatMultiplier> standardMultipliers = new();
        private readonly List<StatMultiplier> derivedMultipliers = new();

        public Stat() { }

        public Stat(float baseValue, float increase, float min, float max)
        {
            this.baseValue = baseValue;
            this.increase = increase;
            valueLimits = new Limits(min, max);
            isDirty = true;
        }

        public Stat DeepCopy() => new(baseValue, increase, valueLimits.Min, valueLimits.Max);

        public void OnBeforeSerialize() { }
        public void OnAfterDeserialize() => isDirty = true;
        public override string ToString() => Value.ToString();

        public void ApplyFlatModifier(float delta)
        {
            if (delta == 0f) return;

            float oldValue = Value;
            standardFlatModifier += delta;
            NotifyChanged(oldValue, includeNonDerived: true);
        }

        public void ApplyDerivedFlatModifier(float delta)
        {
            if (delta == 0f) return;

            float oldValue = Value;
            derivedFlatModifier += delta;
            NotifyChanged(oldValue, includeNonDerived: false);
        }

        public StatMultiplier Multiply(float value)
        {
            StatMultiplier multiplier = new(value);
            AddMultiplier(multiplier);
            return multiplier;
        }

        public void AddMultiplier(StatMultiplier statMultiplier)
        {
            if (standardMultipliers.Contains(statMultiplier)) return;

            standardMultipliers.Add(statMultiplier);
            statMultiplier.OnValueChanged += RecalculateStandardMultiplierValue;
            RecalculateStandardMultiplierValue();
        }

        public void RemoveMultiplier(StatMultiplier statMultiplier)
        {
            if (!standardMultipliers.Remove(statMultiplier)) return;

            statMultiplier.OnValueChanged -= RecalculateStandardMultiplierValue;
            RecalculateStandardMultiplierValue();
        }

        public StatMultiplier MultiplyDerived(float value)
        {
            StatMultiplier multiplier = new(value);
            AddDerivedMultiplier(multiplier);
            return multiplier;
        }

        public void AddDerivedMultiplier(StatMultiplier statMultiplier)
        {
            if (derivedMultipliers.Contains(statMultiplier)) return;

            derivedMultipliers.Add(statMultiplier);
            statMultiplier.OnValueChanged += RecalculateDerivedMultiplierValue;
            RecalculateDerivedMultiplierValue();
        }

        public void RemoveDerivedMultiplier(StatMultiplier statMultiplier)
        {
            if (!derivedMultipliers.Remove(statMultiplier)) return;

            statMultiplier.OnValueChanged -= RecalculateDerivedMultiplierValue;
            RecalculateDerivedMultiplierValue();
        }

        public void Upgrade(int levels)
        {
            float oldValue = Value;
            Level += levels;

            if (increase != 0f)
            {
                NotifyChanged(oldValue, includeNonDerived: true);
            }
        }

        public void Clear()
        {
            OnClear?.Invoke();
            OnClear = null;
            OnValueChanged = null;
            OnNonDerivedValueChanged = null;

            for (int i = 0; i < standardMultipliers.Count; i++)
            {
                standardMultipliers[i].OnValueChanged -= RecalculateStandardMultiplierValue;
            }

            for (int i = 0; i < derivedMultipliers.Count; i++)
            {
                derivedMultipliers[i].OnValueChanged -= RecalculateDerivedMultiplierValue;
            }

            standardMultipliers.Clear();
            derivedMultipliers.Clear();
            standardFlatModifier = 0f;
            derivedFlatModifier = 0f;
            standardMultiplier = 1f;
            derivedMultiplier = 1f;
            Level = 1;
            isDirty = true;
        }

        private void RecalculateValues()
        {
            float basePlusFlat = ScaledBaseValue + standardFlatModifier;
            cachedValueWithoutDerived = Mathf.Clamp(basePlusFlat * standardMultiplier, valueLimits.Min, valueLimits.Max);
            cachedValue = Mathf.Clamp((basePlusFlat + derivedFlatModifier) * standardMultiplier * derivedMultiplier, valueLimits.Min, valueLimits.Max);
            isDirty = false;
        }

        private void RecalculateStandardMultiplierValue()
        {
            float oldValue = Value;
            standardMultiplier = ComputeProduct(standardMultipliers);
            NotifyChanged(oldValue, includeNonDerived: true);
        }

        private void RecalculateDerivedMultiplierValue()
        {
            float oldValue = Value;
            derivedMultiplier = ComputeProduct(derivedMultipliers);
            NotifyChanged(oldValue, includeNonDerived: false);
        }

        private void NotifyChanged(float oldValue, bool includeNonDerived)
        {
            isDirty = true;
            StatUpdate update = new(oldValue);
            OnValueChanged?.Invoke(update);
            if (includeNonDerived) OnNonDerivedValueChanged?.Invoke(update);
        }

        private static float ComputeProduct(List<StatMultiplier> list)
        {
            float product = 1f;
            for (int i = 0; i < list.Count; i++)
            {
                product *= list[i].Value;
            }
            return product;
        }

        public readonly struct StatUpdate
        {
            public readonly float oldValue;

            public StatUpdate(float oldValue)
            {
                this.oldValue = oldValue;
            }
        }
    }
}