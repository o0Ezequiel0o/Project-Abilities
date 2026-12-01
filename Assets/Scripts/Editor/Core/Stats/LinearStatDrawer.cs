using UnityEditor;

namespace Zeke.Stats
{
    [CustomPropertyDrawer(typeof(LinearStat))]
    public sealed class LinearStatDrawer : StackStatDrawerBase
    {
        protected override string GetFormulaText(float start, float increase, float coefficient)
        {
            return $"{coefficient:0.##} * ({start:0.##} + ({increase:0.##} * stacks))";
        }

        protected override float Evaluate(float start, float increase, float coefficient, int stacks)
        {
            return coefficient * (start + (increase * stacks));
        }
    }
}
