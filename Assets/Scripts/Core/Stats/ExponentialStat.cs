using UnityEngine;
using System;

namespace Zeke.Stats
{
    [Serializable]
    public struct ExponentialStat : IStackStat
    {
        [SerializeField] private float startValue;
        [SerializeField] private float increase;
        [SerializeField] private float coefficient;

        public readonly float StartValue => startValue;
        public readonly float Increase => increase;
        public readonly float Coefficient => coefficient;

        public readonly float Value => GetValue(1);

        public readonly float GetValue(int stacks)
        {
            if (coefficient == 0) Debug.LogWarning("Stat has 0 coefficient, perhaps you forgot to set the value?.");
            return coefficient * (startValue + Mathf.Pow(increase, stacks));
        }
    }
}