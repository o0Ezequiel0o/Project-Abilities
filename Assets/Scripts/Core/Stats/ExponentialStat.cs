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

        public readonly float GetValue(int stacks)
        {
            return coefficient * (startValue + Mathf.Pow(increase, stacks));
        }
    }
}