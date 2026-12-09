using System;
using UnityEngine;
using Zeke.Tooltips;

namespace Zeke.StatusEffects.Tooltips
{
    [Serializable]
    public class StatusEffectTooltip : ITooltipProvider
    {
        [SerializeField] private StatusEffectData statusEffect;

        public string BuildDescription() => statusEffect.Description;
    }
}