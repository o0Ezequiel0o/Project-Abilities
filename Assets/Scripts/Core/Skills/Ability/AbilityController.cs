using System;
using System.Collections.Generic;
using UnityEngine;
using VContainer;
using Zeke.Collections;
using Zeke.UpgradeSystem;

namespace Zeke.Abilities
{
    public class AbilityController : MonoBehaviour, IUpgradable
    {
        [Header("Settings")]
        [SerializeField] private Transform spawn;
        [field: SerializeField] public Dictionary<AbilityType, AbilityData> StartAbilities { get; private set; }

        public Transform Spawn => spawn;

        public readonly OrderedAction<IAbility> onAbilityUsed = new OrderedAction<IAbility>();
        public readonly OrderedAction<ChargeInfo> onAbilityChargesUpdated = new OrderedAction<ChargeInfo>();

        public event Action<IAbility> OnAbilityAdded;
        public event Action<IAbility> OnAbilityRemoved;

        public event Action<AbilityOverrideInfo> OnAbilityOverriden;
        public event Action<AbilityType, bool> OnUseAbility;

        public IReadOnlyDictionary<AbilityType, AbilityTypeSlot> AbilityTypeSlots => abilityTypeSlots;

        private readonly Dictionary<AbilityType, AbilityTypeSlot> abilityTypeSlots = new Dictionary<AbilityType, AbilityTypeSlot>();
        private readonly List<IAbility> selectedAbilities = new List<IAbility>();

        private IObjectResolver resolver;

        [Inject]
        public void Construct(IObjectResolver resolver)
        {
            this.resolver = resolver;
        }

        public List<IAbility> GetAllAbilities()
        {
            List<IAbility> allAbilities = new List<IAbility>();

            foreach (AbilityTypeSlot abilityTypeSlot in abilityTypeSlots.Values)
            {
                for (int i = 0; i < abilityTypeSlot.Abilities.Count; i++)
                {
                    allAbilities.Add(abilityTypeSlot.Abilities[i]);
                }
            }

            return allAbilities;
        }

        public AbilityTypeSlot GetAbilityTypeSlot(AbilityType abilityType)
        {
            return abilityTypeSlots[abilityType];
        }

        public bool IsLocked(AbilityType abilityType)
        {
            return abilityTypeSlots[abilityType].IsLocked;
        }

        public bool TryGetAbility(AbilityData abilityData, out IAbility ability)
        {
            foreach (AbilityTypeSlot abilityTypeSlot in abilityTypeSlots.Values)
            {
                if (abilityTypeSlot.TryGetAbility(abilityData, out ability))
                {
                    return true;
                }
            }

            ability = null;
            return false;
        }

        public bool TryGetAbility(AbilityType abilityType, out IAbility ability)
        {
            ability = abilityTypeSlots[abilityType].CurrentAbilitySlot;
            return ability != null;
        }

        public bool CanUseAbility(AbilityType abilityType)
        {
            if (TryGetAbility(abilityType, out IAbility ability))
            {
                return CanUseAbility(ability);
            }

            return false;
        }

        public bool CanUseAbility(IAbility ability)
        {
            return ability.CanActivate();
        }

        public IAbility AddAbility(AbilityData abilityData, AbilityType abilityType)
        {
            return AddAbility(abilityData.CreateModularAbility(this, spawn, gameObject, abilityType), abilityType);
        }

        private IAbility AddAbility(IAbility ability, AbilityType abilityType)
        {
            ability.Inject(resolver);
            ability.Initialize();
            return AddInitializedAbility(ability, abilityType);
        }

        public IAbility AddInitializedAbility(IAbility ability, AbilityType abilityType)
        {
            IAbility overriddenAbility = abilityTypeSlots[abilityType].Add(ability);

            if (overriddenAbility != null)
            {
                OnAbilityOverriden?.Invoke(new AbilityOverrideInfo(ability, overriddenAbility, false));
            }

            OnAbilityAdded?.Invoke(ability);
            RefreshSelectedAbilities();

            return ability;
        }

        public IAbility RemoveAbility(IAbility ability)
        {
            if (TryGetAbilitySlot(ability, out AbilityTypeSlot abilityTypeSlot, out int index))
            {
                ability.Disable();
                OnAbilityRemoved?.Invoke(ability);

                abilityTypeSlot.RemoveAt(index, out IAbility removed, out bool wasCurrent);

                if (wasCurrent && abilityTypeSlot.CurrentAbilitySlot != null)
                {
                    OnAbilityOverriden?.Invoke(new AbilityOverrideInfo(abilityTypeSlot.CurrentAbilitySlot, removed, true));
                }

                RefreshSelectedAbilities();

                return removed;
            }

            return null;
        }

        public IAbility ReplaceAbility(AbilityData replaceAbilityData, AbilityData newAbilityData)
        {
            if (TryGetAbilitySlot(replaceAbilityData, out AbilityTypeSlot abilityTypeSlot, out int index))
            {
                IAbility replaceAbility = abilityTypeSlot.Abilities[index];

                replaceAbility.Disable();
                OnAbilityRemoved?.Invoke(replaceAbility);

                IAbility newAbility = newAbilityData.CreateModularAbility(this, spawn, gameObject, replaceAbility.Type);
                newAbility.Inject(resolver);
                newAbility.Initialize();

                abilityTypeSlot.ReplaceAt(index, newAbility);

                OnAbilityAdded?.Invoke(newAbility);
                RefreshSelectedAbilities();

                return replaceAbility;
            }

            return null;
        }

        public void TryUseAbility(AbilityType abilityType)
        {
            TryUseAbility(abilityType, false);
        }

        public void TryUseAbility(AbilityType abilityType, bool holding)
        {
            if (TryGetAbility(abilityType, out IAbility ability))
            {
                if (IsLocked(abilityType)) return;
                if (holding && !ability.Data.CanHold) return;

                OnUseAbility?.Invoke(abilityType, holding);
                UseAbility(ability, holding);
            }
        }

        public void UpgradeAbility(AbilityData abilityData, int levels)
        {
            if (TryGetAbility(abilityData, out IAbility ability))
            {
                ability.Upgrade(levels);
            }
        }

        public void UpgradeAbility(AbilityType abilityType, int levels)
        {
            abilityTypeSlots[abilityType].UpgradeCurrent(levels);
        }

        public void AddAbilityLock(AbilityLock abilityLock)
        {
            for (int i = 0; i < abilityLock.AbilityLocks.Count; i++)
            {
                abilityTypeSlots[abilityLock.AbilityLocks[i]].AddLock(abilityLock);
            }
        }

        public void RemoveAbilityLock(AbilityLock abilityLock)
        {
            for (int i = 0; i < abilityLock.AbilityLocks.Count; i++)
            {
                abilityTypeSlots[abilityLock.AbilityLocks[i]].RemoveLock(abilityLock);
            }
        }

        void IUpgradable.Upgrade(int levels)
        {
            foreach (IUpgradable abilityTypeSlot in abilityTypeSlots.Values)
            {
                abilityTypeSlot.Upgrade(levels);
            }
        }

        private void Reset()
        {
            spawn = GetComponentInChildren<Transform>();
        }

        private void Awake()
        {
            foreach (AbilityType abilityType in Ability.AbilityTypes)
            {
                abilityTypeSlots.Add(abilityType, new AbilityTypeSlot(abilityType));
            }
        }

        private void Start()
        {
            foreach (AbilityType abilityType in StartAbilities.Keys)
            {
                AddAbility(StartAbilities[abilityType], abilityType);
            }
        }

        private void Update()
        {
            for (int i = 0; i < selectedAbilities.Count; i++)
            {
                selectedAbilities[i]?.Update();
            }
        }

        private void LateUpdate()
        {
            for (int i = 0; i < selectedAbilities.Count; i++)
            {
                selectedAbilities[i]?.LateUpdate();
            }
        }

        private void OnDestroy()
        {
            DestroyAbilities();
        }

        private void RefreshSelectedAbilities()
        {
            selectedAbilities.Clear();

            foreach (AbilityTypeSlot abilityTypeSlot in abilityTypeSlots.Values)
            {
                if (abilityTypeSlot.CurrentAbilitySlot == null) continue;
                selectedAbilities.Add(abilityTypeSlot.CurrentAbilitySlot);
            }
        }

        private bool TryGetAbilitySlot(IAbility ability, out AbilityTypeSlot abilityTypeSlot, out int index)
        {
            foreach (AbilityTypeSlot slot in abilityTypeSlots.Values)
            {
                int foundIndex = slot.IndexOf(ability);

                if (foundIndex >= 0)
                {
                    abilityTypeSlot = slot;
                    index = foundIndex;
                    return true;
                }
            }

            abilityTypeSlot = null;
            index = -1;

            return false;
        }

        private bool TryGetAbilitySlot(AbilityData abilityData, out AbilityTypeSlot abilityTypeSlot, out int index)
        {
            foreach (AbilityTypeSlot slot in abilityTypeSlots.Values)
            {
                int foundIndex = slot.IndexOf(abilityData);

                if (foundIndex >= 0)
                {
                    abilityTypeSlot = slot;
                    index = foundIndex;
                    return true;
                }
            }

            abilityTypeSlot = null;
            index = -1;

            return false;
        }

        private void UseAbility(IAbility ability, bool holding)
        {
            if (ability.TryActivate(holding))
            {
                onAbilityUsed?.Invoke(ability);
            }
        }

        private void DestroyAbility(IAbility ability)
        {
            RemoveAbility(ability)?.Destroy();
        }

        private void DestroyAbilities()
        {
            foreach (AbilityTypeSlot abilityTypeSlot in abilityTypeSlots.Values)
            {
                for (int i = abilityTypeSlot.Abilities.Count - 1; i >= 0; i--)
                {
                    DestroyAbility(abilityTypeSlot.Abilities[i]);
                }
            }
        }
    }
}