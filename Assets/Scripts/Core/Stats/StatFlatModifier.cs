namespace Zeke.Stats
{
    public class StatFlatModifier
    {
        public float Value => value;
        public bool IsApplied => applied;

        private Stat linkedStat;
        private readonly StatLayer layer;

        private float value;
        private bool applied;

        public StatFlatModifier(StatLayer layer = StatLayer.Standard) : this(0f, layer) { }

        public StatFlatModifier(float value, StatLayer layer = StatLayer.Standard)
        {
            this.value = value;
            this.layer = layer;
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

            if (!applied || linkedStat == null) return;

            ApplyDelta(delta);
        }

        private void ApplyDelta(float delta)
        {
            linkedStat.ApplyFlatModifier(delta, layer);
        }

        private void OnStatCleared()
        {
            applied = false;
            linkedStat.OnClear -= OnStatCleared;
            linkedStat = null;
        }
    }
}