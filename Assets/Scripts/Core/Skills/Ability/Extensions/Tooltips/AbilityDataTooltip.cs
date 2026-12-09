using System;
using UnityEngine;
using Zeke.Tooltips;

namespace Zeke.Abilities.Tooltips
{
    [Serializable]
    public class AbilityDataTooltip : ITooltipProvider
    {
        [SerializeField] private AbilityData abilityData;

        public string BuildDescription() => abilityData.BuildDescription();
    }
}
