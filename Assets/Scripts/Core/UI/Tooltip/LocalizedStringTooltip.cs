using System;
using Zeke.Tooltips;

namespace UnityEngine.Localization.Tooltips
{
    [Serializable]
    public class LocalizedStringTooltip : ITooltipProvider
    {
        [SerializeField] private LocalizedString localizedString;

        public string BuildDescription() => localizedString.GetLocalizedString();
    }
}
