using UnityEditor;
using UnityEngine;

namespace Zeke.Stats
{
    [CustomPropertyDrawer(typeof(ReciprocalStat))]
    public sealed class ReciprocalStatDrawer : StackStatDrawerBase
    {
        protected override string GetFormulaText(float start, float increase, float coefficient)
        {
            return $"{coefficient:0.##} * ({increase:0.##} ^ ({start:0.##} + stacks))";
        }

        protected override float Evaluate(float start, float increase, float coefficient, int stacks)
        {
            return coefficient * Mathf.Pow(increase, start + stacks);
        }
    }
}