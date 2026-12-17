using UnityEngine;
using Zeke.DamageSystem;

public class HealthBar : ModularBar
{
    [Space]

    [SerializeField] private HealthBarSettings settings;
    [SerializeField] private StatusBar chip;

    private float chipStartFill = 1f;
    private float chipTimer = 0f;

    private bool chipping = false;

    public override void UpdateBar(HealthType id, float current, float max)
    {
        float combinedOldValue = CombinedValue;
        float combinedOldMaxValue = CombinedMaxValue;

        base.UpdateBar(id, current, max);

        if (chipping) return;

        if (combinedOldValue > CombinedValue)
        {
            StartChipping(combinedOldValue / CombinedMaxValue);
        }
        else if (CombinedMaxValue > combinedOldMaxValue)
        {
            chip.UpdateBar(CombinedValue / CombinedMaxValue);
        }
    }

    public override ModularBar AddBar(HealthType id, Color color, float current, float max, Sprite sprite)
    {
        float combinedOldMaxValue = CombinedMaxValue;

        ModularBar modularBar = base.AddBar(id, color, current, max, sprite);

        if (CombinedMaxValue > combinedOldMaxValue)
        {
            chip.UpdateBar(CombinedValue / CombinedMaxValue);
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

    protected void StartChipping(float startFill)
    {
        chipStartFill = startFill;
        chipping = true;
    }

    protected void StopChipping()
    {
        chipping = false;
        chipTimer = 0f;
    }

    protected void UpdateChipBarFill()
    {
        float combinedValue = CombinedValue;
        float targetFill = combinedValue / CombinedMaxValue;

        chip.UpdateBar(Mathf.Lerp(chipStartFill, targetFill, chipTimer / settings.ChipTime));

        if (chip.Fill == targetFill)
        {
            StopChipping();
        }
    }
}