using UnityEngine;

namespace Zeke.SaveSystem
{
    public class SettingsLoader : MonoBehaviour
    {
        [SerializeField] private SettingsDatabase settingsDatabase;

        private void Awake()
        {
            settingsDatabase.LoadAll();
        }
    }
}