using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization.Tooltips;

namespace Zeke.Tooltips
{
    [CreateAssetMenu(fileName = "Tooltip Links Database", menuName = "Tooltip/Links Database", order = 1)]
    public class TooltipLinksDB : ScriptableObject
    {
        [SerializeField] private Dictionary<string, TooltipInfo> database = new Dictionary<string, TooltipInfo>();

        [Serializable]
        public class TooltipInfo
        {
            [SerializeReference, SerializeReferenceDropdown] private ITooltipProvider provider = new LocalizedStringTooltip();
            public string Description => provider != null ? provider.BuildDescription() : string.Empty;
        }

        public bool TryGetValue(string key, out TooltipInfo toolTipInfo)
        {
            return database.TryGetValue(key, out toolTipInfo);
        }

        public TooltipInfo this[string index] => database[index];
    }
}