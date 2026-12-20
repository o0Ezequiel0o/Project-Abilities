using System;

namespace Zeke.Stats
{
    public class StatMultiplier
    {
        public float Value { get; protected set; } = 1f;

        public event Action OnValueChanged;

        public StatMultiplier() : this(1f) { }

        public StatMultiplier(float multiplier)
        {
            Value = multiplier;
        }

        public virtual void UpdateMultiplier(float newMultiplierValue)
        {
            if (Value != newMultiplierValue)
            {
                Value = newMultiplierValue;
                OnValueChanged?.Invoke();
            }
        }
    }
}