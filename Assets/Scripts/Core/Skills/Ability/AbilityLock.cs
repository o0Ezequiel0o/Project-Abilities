using System.Collections.Generic;
using UnityEngine;
using System;

namespace Zeke.Abilities
{
    [Serializable]
    public class AbilityLock
    {
        [SerializeField] private List<AbilityType> abilityLocks = new List<AbilityType>();

        public IReadOnlyList<AbilityType> AbilityLocks => abilityLocks;

        private static readonly AbilityType[] abilityTypes = (AbilityType[])Enum.GetValues(typeof(AbilityType));

        public static AbilityLock All => new AbilityLock((AbilityType[])abilityTypes.Clone());

        public AbilityLock(params AbilityType[] abilityTypes)
        {
            if (abilityTypes == null) return;

            for (int i = 0; i < abilityTypes.Length; i++)
            {
                if (!abilityLocks.Contains(abilityTypes[i]))
                {
                    abilityLocks.Add(abilityTypes[i]);
                }      
            }
        }
    }
}