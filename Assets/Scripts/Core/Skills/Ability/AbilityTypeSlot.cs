using System.Collections.Generic;
using Zeke.Stats;
using Zeke.UpgradeSystem;

namespace Zeke.Abilities
{
    public class AbilityTypeSlot : IUpgradable
    {
        public IAbility CurrentAbilitySlot => abilities.Count == 0 ? null : abilities[^1];
        public IReadOnlyList<IAbility> Abilities => abilities;
        public IReadOnlyCollection<AbilityLock> AbilityLocks => abilityLocks;

        public AbilityType AbilityType { get; private set; }

        public Stat CooldownMultiplier { get; private set; } = new Stat(1f, 0f, 0f, float.PositiveInfinity);
        public Stat RechargeSpeed { get; private set; } = new Stat(1f, 0f, 0f, float.PositiveInfinity);

        public int Level { get; private set; } = 1;
        public bool IsLocked => abilityLocks.Count > 0;

        private readonly List<IAbility> abilities = new List<IAbility>();
        private readonly HashSet<AbilityLock> abilityLocks = new HashSet<AbilityLock>();

        public AbilityTypeSlot(AbilityType abilityType)
        {
            AbilityType = abilityType;
        }

        internal IAbility Add(IAbility ability)
        {
            SyncLevel(ability);
            abilities.Add(ability);

            if (abilities.Count > 1)
            {
                IAbility overridden = abilities[^2];
                overridden.Disable();
                return overridden;
            }

            return null;
        }

        internal IAbility ReplaceAt(int index, IAbility newAbility)
        {
            IAbility replaced = abilities[index];
            SyncLevel(newAbility);
            abilities[index] = newAbility;
            return replaced;
        }

        internal bool RemoveAt(int index, out IAbility removed, out bool wasCurrent)
        {
            if ((uint)index >= (uint)abilities.Count)
            {
                removed = null;
                wasCurrent = false;
                return false;
            }

            wasCurrent = index == abilities.Count - 1;
            removed = abilities[index];
            abilities.RemoveAt(index);
            return true;
        }

        internal int IndexOf(IAbility ability)
        {
            return abilities.IndexOf(ability);
        }

        internal int IndexOf(AbilityData abilityData)
        {
            for (int i = 0; i < abilities.Count; i++)
            {
                if (abilities[i].Data == abilityData)
                {
                    return i;
                }
            }

            return -1;
        }

        internal bool TryGetAbility(AbilityData abilityData, out IAbility ability)
        {
            int index = IndexOf(abilityData);

            if (index >= 0)
            {
                ability = abilities[index];
                return true;
            }

            ability = null;
            return false;
        }

        internal bool UpgradeCurrent(int levels)
        {
            if (abilities.Count == 0)
            {
                return false;
            }

            abilities[^1].Upgrade(levels);
            return true;
        }

        internal bool AddLock(AbilityLock abilityLock)
        {
            return abilityLocks.Add(abilityLock);
        }

        internal bool RemoveLock(AbilityLock abilityLock)
        {
            return abilityLocks.Remove(abilityLock);
        }

        void IUpgradable.Upgrade(int levels)
        {
            Level += levels;

            for (int i = 0; i < abilities.Count; i++)
            {
                abilities[i].Upgrade(levels);
            }
        }

        private void SyncLevel(IAbility ability)
        {
            if (ability.Level < Level)
            {
                ability.Upgrade(Level - ability.Level);
            }
        }
    }
}