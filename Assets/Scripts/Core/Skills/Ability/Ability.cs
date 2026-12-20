using System;
using System.Collections.Generic;
using UnityEngine;
using VContainer;
using Zeke.Stats;

namespace Zeke.Abilities
{
    public interface IModuleTicker
    {
        public void RegisterInactiveTickable(IInactiveTickableModule tickable);
        public void RegisterActiveTickable(IActiveTickableModule tickable);
        public void RegisterLateTickable(ILateTickableModule tickable);
    }

    public class Ability : IAbility, IModuleTicker
    {
        public static readonly AbilityType[] AbilityTypes = (AbilityType[])Enum.GetValues(typeof(AbilityType));

        public AbilityData Data => data;

        public int Level { get; private set; } = 1;
        public int Charges { get; private set; } = 1;

        public int MaxCharges => maxCharges.ValueInt;

        public float ChargePercentage
        {
            get
            {
                if (CooldownTime <= 0f || Charges == MaxCharges) return 1f;
                return Mathf.Clamp01(CooldownTimer / CooldownTime);
            }
        }

        public float DurationPercentage
        {
            get
            {
                if (DurationTime <= 0f)
                {
                    return 1f;
                }

                return Mathf.Clamp01(DurationTimer / DurationTime);
            }
        }

        public float CooldownTime => cooldownTime.Value * CooldownMultiplier;
        public float CooldownTimer { get; protected set; }

        public float DurationTime => durationTime.Value;

        public float DurationTimer { get; protected set; } = 0f;
        public bool DurationActive { get; protected set; } = false;

        public bool HasCharges => Charges > 0;

        public AbilityType Type => type;

        private bool UsesDuration => DurationTime > 0f;

        private readonly AbilityController controller;

        private readonly Stat cooldownTime;
        private readonly Stat durationTime;
        private readonly Stat maxCharges;

        private readonly Transform spawn;
        private readonly GameObject source;

        private readonly AbilityType type;
        private readonly AbilityData data;

        private readonly List<AbilityModule> modules;

        private readonly List<IInactiveTickableModule> inactiveTickableModules = new List<IInactiveTickableModule>();
        private readonly List<IActiveTickableModule> activeTickableModules = new List<IActiveTickableModule>();
        private readonly List<ILateTickableModule> lateTickableModules = new List<ILateTickableModule>();

        private float CooldownMultiplier => abilitySlot.CooldownMultiplier.Value;

        private readonly AbilityController.AbilityTypeSlot abilitySlot;

        private int queuedLevels = 0;

        public Ability(GameObject source, AbilityData data, AbilityController controller, Transform spawn, AbilityType type, Stat cooldownTime, Stat durationTime, Stat maxCharges, List<AbilityModule> modules)
        {
            this.type = type;

            this.data = data;
            this.spawn = spawn;
            this.source = source;
            this.controller = controller;
            this.modules = modules;

            this.cooldownTime = cooldownTime.DeepCopy();
            this.durationTime = durationTime.DeepCopy();
            this.maxCharges = maxCharges.DeepCopy();

            abilitySlot = controller.AbilityTypeSlots[type];
        }

        public void Inject(IObjectResolver resolver)
        {
            resolver.Inject(this);

            for (int i = 0; i < modules.Count; i++)
            {
                modules[i].Inject(resolver);
            }
        }

        public void Initialize()
        {
            CooldownTimer = CooldownTime;

            for (int i = 0; i < modules.Count; i++)
            {
                modules[i].OnInitialization(controller, spawn, source, this, this);
            }
        }

        public void RegisterInactiveTickable(IInactiveTickableModule module) => RegisterTickable(module, inactiveTickableModules);
        public void RegisterActiveTickable(IActiveTickableModule module) => RegisterTickable(module, activeTickableModules);
        public void RegisterLateTickable(ILateTickableModule module) => RegisterTickable(module, lateTickableModules);

        public void RegisterTickable<T>(T module, List<T> list)
        {
            if (!list.Contains(module)) list.Add(module);
        }

        public void SetCharges(int amount)
        {
            if (Charges == amount) return;

            int previousCharges = Charges;

            Charges = Mathf.Clamp(amount, 0, MaxCharges);

            if (Charges == MaxCharges)
            {
                //Set the cooldown to full because the last charge is fully charged.
                CooldownTimer = CooldownTime;
            }

            if (previousCharges == MaxCharges && previousCharges > amount)
            {
                //If we had max charges and we lost any then we reset the cooldown.
                CooldownTimer = 0f;
            }

            controller.onAbilityChargesUpdated?.Invoke(new ChargeInfo(this, previousCharges, Charges, Charges - previousCharges));
        }

        public void SetDuration(int amount)
        {
            DurationTimer = Mathf.Max(0f, amount);
        }

        public void SetCooldownTimer(float amount)
        {
            if (Charges == MaxCharges) return;
            
            CooldownTimer = Mathf.Clamp(amount, 0f, CooldownTime);

            if (CooldownTimer >= CooldownTime)
            {
                SetCharges(Charges + 1);

                if (Charges < MaxCharges)
                {
                    CooldownTimer = 0f;
                }
            }
        }

        public bool TryActivate(bool holding)
        {
            if (CanActivate() && CanActivateBase())
            {
                Activate(holding);

                if (!DurationActive)
                {
                    Deactivate();
                }

                return true;
            }
            else if (DurationActive && data.CanManuallyDeactivate)
            {
                TryDeactivate();
            }

            return false;
        }

        public void Disable()
        {
            if (DurationActive)
            {
                Deactivate();
            }
        }

        public void TryDeactivate()
        {
            if (DurationActive)
            {
                Deactivate();
            }
        }

        public void QueueUpgrade(int levels)
        {
            if (CanUpgrade())
            {
                Upgrade(levels);
            }
            else
            {
                queuedLevels += levels;
            }
        }

        public void Update()
        {
            CheckQueuedUpgrades();

            if (DurationActive)
            {
                for (int i = 0; i < activeTickableModules.Count; i++)
                {
                    activeTickableModules[i].UpdateActive();
                }

                UpdateActiveBase();
            }
            else
            {
                for (int i = 0; i < inactiveTickableModules.Count; i++)
                {
                    inactiveTickableModules[i].UpdateInactive();
                }
            }
        }

        public void LateUpdate()
        {
            for (int i = 0; i < lateTickableModules.Count; i++)
            {
                lateTickableModules[i].LateUpdate();
            }
        }

        public bool CanActivate()
        {
            if (CooldownTimer < CooldownTime && Charges == 0)
            {
                return false;
            }

            for (int i = 0; i < modules.Count; i++)
            {
                if (!modules[i].CanActivate())
                {
                    return false;
                }
            }

            return true;
        }

        private bool CanUpgrade()
        {
            for (int i = 0; i < modules.Count; i++)
            {
                if (!modules[i].CanUpgrade())
                {
                    return false;
                }
            }

            return true;
        }

        public void Destroy()
        {
            for (int i = 0; i < modules.Count; i++)
            {
                modules[i].Destroy();
            }
        }

        private void Activate(bool holding)
        {
            bool resetCooldown = Charges == MaxCharges;

            SetCharges(Charges - 1);

            for (int i = 0; i < modules.Count; i++)
            {
                modules[i].Activate(holding);
            }

            if (resetCooldown) CooldownTimer = 0f;
            if (UsesDuration) DurationActive = true;
        }

        private void Deactivate()
        {
            for (int i = 0; i < modules.Count; i++)
            {
                modules[i].Deactivate();
            }

            if (UsesDuration)
            {
                DurationTimer = 0f;
                DurationActive = false;
            }
        }

        private void Upgrade(int levels)
        {
            for (int i = 0; i < modules.Count; i++)
            {
                modules[i].Upgrade(levels);
            }

            cooldownTime.Upgrade(levels);
            durationTime.Upgrade(levels);
            maxCharges.Upgrade(levels);

            Level += levels;
        }

        private void UpdateActiveBase()
        {
            DurationTimer += Time.deltaTime;

            if (DurationTimer > DurationTime)
            {
                Deactivate();
            }
        }

        private bool CanActivateBase()
        {
            return HasCharges && !DurationActive;
        }

        private void CheckQueuedUpgrades()
        {
            if (queuedLevels == 0) return;
            if (!CanUpgrade()) return;

            Upgrade(queuedLevels);

            queuedLevels = 0;
        }

        public readonly struct ChargeInfo
        {
            public readonly IAbility ability;

            public readonly int previousCharges;
            public readonly int currentCharges;

            public readonly int newCharges;

            public ChargeInfo(IAbility ability, int previousCharges, int currentCharges, int newCharges)
            {
                this.ability = ability;

                this.previousCharges = previousCharges;
                this.currentCharges = currentCharges;
                this.newCharges = newCharges;
            }
        }
    }
}