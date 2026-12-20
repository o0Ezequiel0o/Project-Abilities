namespace Zeke.Stats
{
    public class StatFlatModifier
    {
        public float Value => value;
        public bool IsApplied => applied;

        private readonly Stat targetStat;
        private readonly bool derived;

        private float value;
        private bool applied;

        public StatFlatModifier(Stat stat, float value, bool derived = false)
        {
            targetStat = stat;
            this.value = value;
            this.derived = derived;
        }

        public void Apply()
        {
            if (applied) return;
            applied = true;
            ApplyDelta(value);
            targetStat.OnClear += OnStatCleared;
        }

        public void Remove()
        {
            if (!applied) return;
            applied = false;
            ApplyDelta(-value);
            targetStat.OnClear -= OnStatCleared;
        }

        public void UpdateValue(float newValue)
        {
            if (value == newValue) return;

            float delta = newValue - value;
            value = newValue;

            if (applied && targetStat != null)
            {
                ApplyDelta(delta);
            }
        }

        private void ApplyDelta(float delta)
        {
            if (derived) targetStat.ApplyDerivedFlatModifier(delta);
            else targetStat.ApplyFlatModifier(delta);
        }

        private void OnStatCleared()
        {
            applied = false;
            targetStat.OnClear -= OnStatCleared;
        }
    }
}