using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEngine.Localization;

namespace Zeke.Tooltips
{
    [CreateAssetMenu(fileName = "Tooltip Links Database", menuName = "Tooltip/Links Database", order = 1)]
    public class TooltipLinksDB : ScriptableObject
    {
        [SerializeField] private Dictionary<string, TooltipInfo> database = new Dictionary<string, TooltipInfo>();

        [Serializable]
        public struct TooltipInfo
        {
            [SerializeField] private LocalizedString description;

            public readonly string Description => description.GetLocalizedString();
        }

        public bool TryGetValue(string key, out TooltipInfo toolTipInfo)
        {
            return database.TryGetValue(key, out toolTipInfo);
        }

        public TooltipInfo this[string index]
        {
            get
            {
                return database[index];
            }
        }
    }
}