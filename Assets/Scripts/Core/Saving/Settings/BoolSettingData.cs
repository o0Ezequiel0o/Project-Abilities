using UnityEngine;
using System;

namespace Zeke.SaveSystem
{
    [CreateAssetMenu(fileName = "New Bool Setting", menuName = "Settings/Setting/Bool", order = 3)]
    public class BoolSettingData : SettingData
    {
        [SerializeField] private bool defaultValue = true;

        [NonSerialized] private bool currentValue;
        [NonSerialized] private Action<bool> onValueChanged;

        public event Action<bool> OnValueChanged
        {
            add => onValueChanged += value;
            remove => onValueChanged -= value;
        }

        public bool Value
        {
            get => currentValue;
            set
            {
                if (currentValue == value) return;
                currentValue = value;
                onValueChanged?.Invoke(currentValue);
            }
        }

        public override void Load()
        {
            int defaultInt = defaultValue ? 1 : 0;
            currentValue = PlayerPrefs.GetInt(Key, defaultInt) == 1;
            onValueChanged?.Invoke(currentValue);
        }

        public override void Save()
        {
            PlayerPrefs.SetInt(Key, currentValue ? 1 : 0);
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