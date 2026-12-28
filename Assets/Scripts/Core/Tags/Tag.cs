using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization;

namespace Zeke.Tags
{
    [CreateAssetMenu(fileName = "New Tag", menuName = "Tags/New Tag", order = 1)]
    public class Tag : ScriptableObject
    {
        [SerializeField] private LocalizedString displayName;

        public static IReadOnlyList<Tag> None = Array.Empty<Tag>();

        public string DisplayName => displayName.GetLocalizedString();
    }
}