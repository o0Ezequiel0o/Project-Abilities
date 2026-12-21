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

        public static AbilityLock All => new AbilityLock((AbilityType[])Ability.AbilityTypes.Clone());

        public AbilityLock(AbilityType abilityType)
        {
            abilityLocks.Add(abilityType);
        }

        public AbilityLock(params AbilityType[] abilityTypes)
        {
            if (abilityTypes == null) return;

            for (int i = 0; i < abilityTypes.Length; i++)
            {
                AddAbilityLock(abilityTypes[i]); 
            }
        }

        private void AddAbilityLock(AbilityType abilityType)
        {
            if (!abilityLocks.Contains(abilityType))
            {
                abilityLocks.Add(abilityType);
            }
        }
    }
}