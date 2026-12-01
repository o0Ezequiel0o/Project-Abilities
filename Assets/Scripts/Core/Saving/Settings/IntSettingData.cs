using UnityEngine;
using System;

namespace Zeke.SaveSystem
{
    [CreateAssetMenu(fileName = "New Int Setting", menuName = "Settings/Setting/Int", order = 2)]
    public class IntSettingData : SettingData
    {
        [SerializeField] private int defaultValue = 5;

        [field: Space]

        [field: SerializeField] public int MinValue { get; private set; } = 0;
        [field: SerializeField] public int MaxValue { get; private set; } = 10;

        [NonSerialized] private int currentValue;
        [NonSerialized] private Action<int> onValueChanged;

        public event Action<int> OnValueChanged
        {
            add => onValueChanged += value;
            remove => onValueChanged -= value;
        }

        public int Value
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
            Value = PlayerPrefs.GetInt(Key, defaultValue);
        }

        public override void Save()
        {
            PlayerPrefs.SetInt(Key, currentValue);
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