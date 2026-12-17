using TMPro;
using UnityEngine;

public class ScreenHealthBar : HealthBar
{
    [Space]

    [SerializeField] private TextMeshProUGUI amount;

    protected override void UpdateBarRendering()
    {
        base.UpdateBarRendering();
        amount.text = NumberFormatter.FormatNumber(Mathf.Ceil(CombinedValue));
    }
}