using System.Collections.Generic;
using UnityEngine;
using System;

namespace Zeke.Abilities
{
    [Serializable]
    public class AbilityLock
    {
        [SerializeField] private List<AbilityType> abilityTypes = new List<AbilityType>();

        public IReadOnlyList<AbilityType> AbilityTypes => abilityTypes;

        public AbilityLock(params AbilityType[] abilityTypes)
        {
            if (abilityTypes == null) return;

            for (int i = 0; i < abilityTypes.Length; i++)
            {
                if (!this.abilityTypes.Contains(abilityTypes[i]))
                {
                    this.abilityTypes.Add(abilityTypes[i]);
                }      
            }
        }
    }
}