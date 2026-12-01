using UnityEngine;
using UnityEngine.UI;

namespace Zeke.SaveSystem
{
    public class SliderOption : MonoBehaviour
    {
        [SerializeField] private FloatSettingData setting;
        [SerializeField] private Slider slider;

        private void Reset()
        {
            slider = GetComponentInChildren<Slider>();
        }

        private void OnEnable()
        {
            if (setting == null) return;

            slider.minValue = setting.MinValue;
            slider.maxValue = setting.MaxValue;

            slider.SetValueWithoutNotify(setting.Value);

            slider.onValueChanged.AddListener(OnSliderChanged);
            setting.OnValueChanged += OnSettingChanged;
        }

        private void OnDisable()
        {
            slider.onValueChanged.RemoveListener(OnSliderChanged);
            if (setting != null) setting.OnValueChanged -= OnSettingChanged;
        }

        private void OnSliderChanged(float value) => setting.Value = value;
        private void OnSettingChanged(float value) => slider.SetValueWithoutNotify(value);
    }
}