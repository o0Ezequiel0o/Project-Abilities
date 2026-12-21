namespace Zeke.Stats
{
    public class StatFlatModifier
    {
        public float Value => value;
        public bool IsApplied => applied;

        private Stat linkedStat;
        private readonly bool derived;

        private float value;
        private bool applied;

        public StatFlatModifier(bool derived = false) : this(0f, derived) { }

        public StatFlatModifier(float value, bool derived = false)
        {
            this.value = value;
            this.derived = derived;
        }

        public StatFlatModifier Apply(Stat stat)
        {
            if (linkedStat == stat) return this;
            if (linkedStat != null) Remove();

            linkedStat = stat;
            ApplyDelta(value);
            linkedStat.OnClear += OnStatCleared;
            applied = true;

            return this;
        }

        public void Remove()
        {
            if (applied)
            {
                applied = false;
                linkedStat.OnClear -= OnStatCleared;
                ApplyDelta(-value);
                linkedStat = null;
            }
        }

        public void UpdateValue(float newValue)
        {
            if (value == newValue) return;

            float delta = newValue - value;
            value = newValue;

            if (applied && linkedStat != null)
            {
                ApplyDelta(delta);
            }
        }

        private void ApplyDelta(float delta)
        {
            if (derived) linkedStat.ApplyDerivedFlatModifier(delta);
            else linkedStat.ApplyFlatModifier(delta);
        }

        private void OnStatCleared()
        {
            applied = false;
            linkedStat.OnClear -= OnStatCleared;
            linkedStat = null;
        }
    }
}