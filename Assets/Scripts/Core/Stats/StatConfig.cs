using System;
using UnityEngine;

namespace Zeke.Stats
{
    [Serializable]
    public struct StatConfig
    {
        [SerializeField] private float baseValue = 1f;
        [SerializeField] private float increase = 0f;
        [SerializeField] private Limits valueLimits;

        public readonly float Value => baseValue;
        public readonly float Increase => increase;

        public StatConfig() { }

        public StatConfig(float baseValue, float increase, float min, float max)
        {
            this.baseValue = baseValue;
            this.increase = increase;
            valueLimits = new Limits(min, max);
        }

        public readonly override string ToString() => Value.ToString();

        public readonly Stat Create() => new Stat(baseValue, increase, valueLimits.Min, valueLimits.Max);
    }
}