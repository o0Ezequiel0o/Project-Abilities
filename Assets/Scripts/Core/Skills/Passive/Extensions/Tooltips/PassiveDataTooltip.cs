using System;
using UnityEngine;
using Zeke.Tooltips;

[Serializable]
public class PassiveDataTooltip : ITooltipProvider
{
    [SerializeField] private PassiveData passiveData;

    public string BuildDescription() => passiveData.Description;
}