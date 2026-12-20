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

        ///<summary>When you want to read the real value of a stat.</summary>
        public event Action<StatUpdate> OnValueChanged;

        ///<summary>When you update a Derived value to avoid circular dependency (like a stat scaling based on another). Does not calculate other derived values. </summary>
        public event Action<StatUpdate> OnNonDerivedValueChanged;

        private float standardFlatModifier = 0f;
        private float derivedFlatModifier = 0f;

        private float standardMultiplier = 1f;
        private float derivedMultiplier = 1f;

        private float cachedValue;
        private float cachedValueWithoutDerived;
        private bool isDirty = true;

        private float ScaledBaseValue => baseValue + (increase * (Level - 1));

        private readonly List<StatMultiplier> standardMultipliers = new List<StatMultiplier>();
        private readonly List<StatMultiplier> derivedMultipliers = new List<StatMultiplier>();

        public Stat() { }

        public Stat(Stat original) : this(original.baseValue, original.increase, original.valueLimits.Min, original.valueLimits.Max) { }

        public Stat(float baseValue, float increase, float min, float max)
        {
            this.baseValue = baseValue;
            this.increase = increase;
            valueLimits = new Limits(min, max);
            isDirty = true;
        }

        private void RecalculateValues()
        {
            float basePlusFlat = ScaledBaseValue + standardFlatModifier;
            cachedValueWithoutDerived = Mathf.Clamp(basePlusFlat * standardMultiplier, valueLimits.Min, valueLimits.Max);
            cachedValue = Mathf.Clamp((basePlusFlat + derivedFlatModifier) * standardMultiplier * derivedMultiplier, valueLimits.Min, valueLimits.Max);
            isDirty = false;
        }

        public void OnBeforeSerialize() { }

        public void OnAfterDeserialize()
        {
            isDirty = true;
        }

        public override string ToString()
        {
            return Value.ToString();
        }

        public void ApplyFlatModifier(params float[] increase)
        {
            float oldValue = Value;
            bool updated = false;

            for (int i = 0; increase.Length > i; i++)
            {
                standardFlatModifier += increase[i];

                if (increase[i] != 0f)
                {
                    updated = true;
                }
            }

            if (updated)
            {
                isDirty = true;
                OnValueChanged?.Invoke(new StatUpdate(oldValue));
                OnNonDerivedValueChanged?.Invoke(new StatUpdate(oldValue));
            }
        }

        public void ApplyDerivedFlatModifier(params float[] increase)
        {
            float oldValue = Value;
            bool updated = false;

            for (int i = 0; increase.Length > i; i++)
            {
                derivedFlatModifier += increase[i];

                if (increase[i] != 0f)
                {
                    updated = true;
                }
            }

            if (updated)
            {
                isDirty = true;
                OnValueChanged?.Invoke(new StatUpdate(oldValue));
            }
        }

        public StatMultiplier Multiply(float value)
        {
            StatMultiplier multiplier = new StatMultiplier(value);
            AddMultiplier(multiplier);
            return multiplier;
        }

        public void AddMultiplier(StatMultiplier statMultiplier)
        {
            if (!standardMultipliers.Contains(statMultiplier))
            {
                standardMultipliers.Add(statMultiplier);
                statMultiplier.OnValueChanged += RecalculateStandardMultiplierValue;

                RecalculateStandardMultiplierValue();
            }
        }

        public void RemoveMultiplier(StatMultiplier statMultiplier)
        {
            if (!standardMultipliers.Remove(statMultiplier)) return;
            statMultiplier.OnValueChanged -= RecalculateStandardMultiplierValue;

            RecalculateStandardMultiplierValue();
        }

        public StatMultiplier MultiplyDerived(float value)
        {
            StatMultiplier multiplier = new StatMultiplier(value);
            AddDerivedMultiplier(multiplier);
            return multiplier;
        }

        public void AddDerivedMultiplier(StatMultiplier statMultiplier)
        {
            if (!derivedMultipliers.Contains(statMultiplier))
            {
                derivedMultipliers.Add(statMultiplier);
                statMultiplier.OnValueChanged += RecalculateDerivedMultiplierValue;

                RecalculateDerivedMultiplierValue();
            }
        }

        public void RemoveDerivedMultiplier(StatMultiplier statMultiplier)
        {
            if (!derivedMultipliers.Remove(statMultiplier)) return;
            statMultiplier.OnValueChanged -= RecalculateDerivedMultiplierValue;

            RecalculateDerivedMultiplierValue();
        }

        private void RecalculateStandardMultiplierValue()
        {
            float oldValue = Value;
            standardMultiplier = 1f;

            for (int i = 0; standardMultipliers.Count > i; i++)
            {
                standardMultiplier *= standardMultipliers[i].Value;
            }

            isDirty = true;
            OnValueChanged?.Invoke(new StatUpdate(oldValue));
            OnNonDerivedValueChanged?.Invoke(new StatUpdate(oldValue));
        }

        private void RecalculateDerivedMultiplierValue()
        {
            float oldValue = Value;
            derivedMultiplier = 1f;

            for (int i = 0; derivedMultipliers.Count > i; i++)
            {
                derivedMultiplier *= derivedMultipliers[i].Value;
            }

            isDirty = true;
            OnValueChanged?.Invoke(new StatUpdate(oldValue));
        }

        public void Upgrade(int levels)
        {
            float oldValue = Value;
            Level += levels;

            if (increase != 0f)
            {
                isDirty = true;
                OnValueChanged?.Invoke(new StatUpdate(oldValue));
                OnNonDerivedValueChanged?.Invoke(new StatUpdate(oldValue));
            }
        }

        public void Clear()
        {
            OnClear?.Invoke();
            OnClear = null;

            for (int i = 0; i < standardMultipliers.Count; i++)
            {
                standardMultipliers[i].OnValueChanged -= RecalculateStandardMultiplierValue;
            }

            for (int i = 0; i < derivedMultipliers.Count; i++)
            {
                derivedMultipliers[i].OnValueChanged -= RecalculateDerivedMultiplierValue;
            }

            OnValueChanged = null;
            OnNonDerivedValueChanged = null;
            standardMultipliers.Clear();
            derivedMultipliers.Clear();
            standardFlatModifier = 0f;
            derivedFlatModifier = 0f;
            standardMultiplier = 1f;
            derivedMultiplier = 1f;
            Level = 1;
            isDirty = true;
        }

        public Stat DeepCopy()
        {
            return new Stat(baseValue, increase, valueLimits.Min, valueLimits.Max);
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