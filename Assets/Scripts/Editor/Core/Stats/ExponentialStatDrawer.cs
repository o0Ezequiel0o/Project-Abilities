using UnityEditor;
using UnityEngine;

namespace Zeke.Stats
{
    [CustomPropertyDrawer(typeof(ExponentialStat))]
    public sealed class ExponentialStatDrawer : StackStatDrawerBase
    {
        protected override string GetFormulaText(float start, float increase, float coefficient)
        {
            return $"{coefficient:0.##} * ({start:0.##} + ({increase:0.##} ^ stacks))";
        }

        protected override float Evaluate(float start, float increase, float coefficient, int stacks)
        {
            return coefficient * (start + Mathf.Pow(increase, stacks));
        }
    }
}