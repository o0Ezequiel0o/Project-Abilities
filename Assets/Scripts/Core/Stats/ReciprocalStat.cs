using System;
using UnityEngine;

namespace Zeke.Stats
{
    [Serializable]
    public struct ReciprocalStat : IStackStat
    {
        [SerializeField] private float startValue;
        [SerializeField] private float increase;
        [SerializeField] private float coefficient;

        public readonly float StartValue => startValue;
        public readonly float Increase => increase;
        public readonly float Coefficient => coefficient;

        public readonly float GetValue(int stacks)
        {
            return coefficient * Mathf.Pow(increase, startValue + stacks);
        }
    }
}