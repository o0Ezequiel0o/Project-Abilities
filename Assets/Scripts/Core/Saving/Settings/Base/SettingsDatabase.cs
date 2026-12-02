using System.Collections.Generic;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Zeke.SaveSystem
{
    [CreateAssetMenu(fileName = "New Settings Database", menuName = "Settings/Settings Database")]
    public class SettingsDatabase : ScriptableObject
    {
        [SerializeField] private List<SettingData> settings = new List<SettingData>();

        public void LoadAll()
        {
            for (int i = 0; i < settings.Count; i++)
            {
                settings[i].Load();
            }
        }

        public void SaveAll()
        {
            for (int i = 0; i < settings.Count; i++)
            {
                settings[i].Save();
            }

            PlayerPrefs.Save();
        }

        public void ResetAll()
        {
            for (int i = 0; i < settings.Count; i++)
            {
                settings[i].ResetToDefault();
            }

            SaveAll();
        }

#if UNITY_EDITOR

        [ContextMenu("Find All Settings In Project")]
        private void FindAllSettingsInProject()
        {
            settings.Clear();
            string[] guids = AssetDatabase.FindAssets($"t:{nameof(SettingData)}");

            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                SettingData setting = AssetDatabase.LoadAssetAtPath<SettingData>(path);
                if (setting != null)
                {
                    settings.Add(setting);
                }
            }

            EditorUtility.SetDirty(this);
            Debug.Log($"[SettingsDatabase] Found and added {settings.Count} settings.");
        }
#endif
    }
}