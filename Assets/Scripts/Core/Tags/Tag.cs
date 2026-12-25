using UnityEngine;
using UnityEngine.Localization;

namespace Zeke.Tags
{
    [CreateAssetMenu(fileName = "New Tag", menuName = "Tags/New Tag", order = 1)]
    public class Tag : ScriptableObject
    {
        [SerializeField] private LocalizedString displayName;

        public string DisplayName => displayName.GetLocalizedString();
    }
}