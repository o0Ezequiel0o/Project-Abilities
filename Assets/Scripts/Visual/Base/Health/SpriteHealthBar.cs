using UnityEngine;
using Zeke.DamageSystem;

public class SpriteHealthBar : SpriteModularBar
{
    [Space]

    [SerializeField] private HealthBarSettings settings;
    [SerializeField] private Transform chip;

    private float chipStart = 1f;
    private float chipTimer = 0f;
    private bool chipping = false;

    private float SafeCombinedFill => CombinedMaxValue > 0f ? Mathf.Clamp01(CombinedValue / CombinedMaxValue) : 0f;

    public override void ResetAllBars()
    {
        base.ResetAllBars();
        StopChipping();
        UpdateChip(0f);
    }

    public override void ResetValues()
    {
        base.ResetValues();
        StopChipping();
    }

    public override void ResetBar(HealthType id, float current, float max)
    {
        StopChipping();
        base.ResetBar(id, current, max);
    }

    public override void ResetBar(HealthType id, float current, float max, bool updateRendering)
    {
        base.ResetBar(id, current, max, updateRendering);
        if (!chipping)
        {
            UpdateChip(SafeCombinedFill);
        }
    }

    public override void UpdateBar(HealthType id, float current, float max)
    {
        float combinedOldValue = CombinedValue;
        float combinedOldMaxValue = CombinedMaxValue;

        base.UpdateBar(id, current, max);

        if (chipping)
        {
            // Keep chip snapped if health healed past it or max health changed mid-chip
            if (chip.localScale.x < SafeCombinedFill || !Mathf.Approximately(CombinedMaxValue, combinedOldMaxValue))
            {
                StopChipping();
                UpdateChip(SafeCombinedFill);
            }
            return;
        }

        if (combinedOldValue > CombinedValue)
        {
            float startFill = CombinedMaxValue > 0f
                ? Mathf.Min(combinedOldValue, CombinedMaxValue) / CombinedMaxValue
                : 0f;

            StartChipping(startFill);
        }
        else if (!Mathf.Approximately(CombinedMaxValue, combinedOldMaxValue) || CombinedValue > combinedOldValue)
        {
            UpdateChip(SafeCombinedFill);
        }
    }

    public override SpriteModularBar AddBar(HealthType id, Color color, float current, float max, Sprite sprite, bool updateRendering = true)
    {
        float combinedOldMaxValue = CombinedMaxValue;

        SpriteModularBar modularBar = base.AddBar(id, color, current, max, sprite, updateRendering);

        if (!chipping && !Mathf.Approximately(CombinedMaxValue, combinedOldMaxValue))
        {
            UpdateChip(SafeCombinedFill);
        }

        return modularBar;
    }

    private void Update()
    {
        if (chipping)
        {
            chipTimer += Time.deltaTime;
            UpdateChipBarFill();
        }
    }

    private void UpdateChip(float percentage)
    {
        if (chip == null) return;

        percentage = Mathf.Clamp01(percentage);
        chip.localScale = new Vector2(percentage, 1f);
        chip.localPosition = new Vector2((percentage - 1f) * 0.5f, 0f);
    }

    protected void StartChipping(float start)
    {
        chipStart = Mathf.Clamp01(start);
        chipTimer = 0f;
        chipping = true;
        UpdateChip(chipStart);
    }

    protected void StopChipping()
    {
        chipping = false;
        chipTimer = 0f;
    }

    protected void UpdateChipBarFill()
    {
        float targetFill = SafeCombinedFill;
        float t = settings.ChipTime > 0f ? Mathf.Clamp01(chipTimer / settings.ChipTime) : 1f;
        float currentFill = Mathf.Lerp(chipStart, targetFill, t);

        if (t >= 1f || currentFill <= targetFill)
        {
            StopChipping();
            UpdateChip(targetFill);
            return;
        }

        UpdateChip(currentFill);
    }
}