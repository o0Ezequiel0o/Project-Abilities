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
        public event Action<StatUpdate> OnValueChanged;
        public event Action<StatUpdate> OnNonDerivedValueChanged;

        private readonly LayerData standard;
        private readonly LayerData derived;

        private float cachedValue;
        private float cachedValueWithoutDerived;
        private bool isDirty = true;

        private float ScaledBaseValue => baseValue + (increase * (Level - 1));

        public Stat()
        {
            standard = new LayerData(this, includeNonDerived: true);
            derived = new LayerData(this, includeNonDerived: false);
        }

        public Stat(float baseValue, float increase, float min, float max) : this()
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

        public void ApplyFlatModifier(float delta, StatLayer layer = StatLayer.Standard)
        {
            if (delta == 0f) return;

            float oldValue = Value;
            LayerData data = GetLayer(layer);
            data.flat += delta;
            NotifyChanged(oldValue, data.includeNonDerived);
        }

        public StatMultiplier Multiply(float value, StatLayer layer = StatLayer.Standard)
        {
            StatMultiplier multiplier = new(value);
            AddMultiplier(multiplier, layer);
            return multiplier;
        }

        public void AddMultiplier(StatMultiplier statMultiplier, StatLayer layer = StatLayer.Standard) => GetLayer(layer).AddMultiplier(statMultiplier);
        public void RemoveMultiplier(StatMultiplier statMultiplier, StatLayer layer = StatLayer.Standard) => GetLayer(layer).RemoveMultiplier(statMultiplier);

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

            standard.Clear();
            derived.Clear();
            Level = 1;
            isDirty = true;
        }

        private LayerData GetLayer(StatLayer layer) => layer == StatLayer.Standard ? standard : derived;

        private void RecalculateValues()
        {
            float basePlusFlat = ScaledBaseValue + standard.flat;
            cachedValueWithoutDerived = Mathf.Clamp(basePlusFlat * standard.product, valueLimits.Min, valueLimits.Max);
            cachedValue = Mathf.Clamp((basePlusFlat + derived.flat) * standard.product * derived.product, valueLimits.Min, valueLimits.Max);
            isDirty = false;
        }

        private void NotifyChanged(float oldValue, bool includeNonDerived)
        {
            isDirty = true;
            StatUpdate update = new(oldValue);
            OnValueChanged?.Invoke(update);
            if (includeNonDerived) OnNonDerivedValueChanged?.Invoke(update);
        }

        private sealed class LayerData
        {
            public float flat;
            public float product = 1f;
            public readonly bool includeNonDerived;

            private readonly Stat owner;
            private readonly List<StatMultiplier> multipliers = new();
            private readonly Action recalculateAction;

            public LayerData(Stat owner, bool includeNonDerived)
            {
                this.owner = owner;
                this.includeNonDerived = includeNonDerived;
                recalculateAction = Recalculate;
            }

            public void AddMultiplier(StatMultiplier multiplier)
            {
                if (multipliers.Contains(multiplier)) return;

                multipliers.Add(multiplier);
                multiplier.OnValueChanged += recalculateAction;
                Recalculate();
            }

            public void RemoveMultiplier(StatMultiplier multiplier)
            {
                if (!multipliers.Remove(multiplier)) return;

                multiplier.OnValueChanged -= recalculateAction;
                Recalculate();
            }

            public void Clear()
            {
                for (int i = 0; i < multipliers.Count; i++)
                {
                    multipliers[i].OnValueChanged -= recalculateAction;
                }

                multipliers.Clear();
                flat = 0f;
                product = 1f;
            }

            private void Recalculate()
            {
                float oldValue = owner.Value;
                product = 1f;

                for (int i = 0; i < multipliers.Count; i++)
                {
                    product *= multipliers[i].Value;
                }

                owner.NotifyChanged(oldValue, includeNonDerived);
            }
        }
    }
}