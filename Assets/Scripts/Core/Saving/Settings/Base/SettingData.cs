using UnityEngine;

namespace Zeke.SaveSystem
{
    public abstract class SettingData : ScriptableObject
    {
        [field: SerializeField] public string Key { get; private set; }

        public abstract void Load();

        public abstract void Save();

        public abstract void ResetToDefault();

        private void OnValidate()
        {
            if (string.IsNullOrWhiteSpace(Key))
            {
                Key = name;
            }
        }
    }
}