using UnityEngine;
using System;

namespace Zeke.SaveSystem
{
    [CreateAssetMenu(fileName = "New Float Setting", menuName = "Settings/Setting/Float", order = 1)]
    public class FloatSettingData : SettingData
    {
        [SerializeField] private float defaultValue = 0.5f;

        [field: Space]

        [field: SerializeField] public float MinValue { get; private set; } = 0f;
        [field: SerializeField] public float MaxValue { get; private set; } = 1f;

        [SerializeField] private float currentValue;
        [NonSerialized] private Action<float> onValueChanged;

        public event Action<float> OnValueChanged
        {
            add => onValueChanged += value;
            remove => onValueChanged -= value;
        }

        public float Value
        {
            get => currentValue;
            set
            {
                currentValue = Mathf.Clamp(value, MinValue, MaxValue);
                onValueChanged?.Invoke(currentValue);
            }
        }

        public override void Load()
        {
            Value = PlayerPrefs.GetFloat(Key, defaultValue);
        }

        public override void Save()
        {
            PlayerPrefs.SetFloat(Key, currentValue);
        }

        public override void ResetToDefault()
        {
            Value = defaultValue;
        }

        private void OnEnable()
        {
            currentValue = defaultValue;
        }

        private void OnDisable()
        {
            onValueChanged = null;
            currentValue = defaultValue;
        }
    }
}