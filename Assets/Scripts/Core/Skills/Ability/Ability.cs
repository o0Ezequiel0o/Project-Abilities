using System;
using System.Collections.Generic;
using UnityEngine;
using VContainer;
using Zeke.Stats;

namespace Zeke.Abilities
{
    public class Ability : IAbility
    {
        public static readonly AbilityType[] AbilityTypes = (AbilityType[])Enum.GetValues(typeof(AbilityType));

        public AbilityData Data => data;

        public int Level { get; private set; }

        public int Charges { get; private set; }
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
        public float DurationTimer { get; protected set; }

        public bool DurationActive { get; protected set; }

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

        private float CooldownMultiplier => controller.AbilityTypeSlots[type].CooldownMultiplier.Value;

        private int queuedLevels = 0;

        public Ability(GameObject source, AbilityData data, AbilityController controller, Transform spawn, AbilityType type, Stat cooldownTime, Stat durationTime, Stat maxCharges)
        {
            this.type = type;

            this.data = data;
            this.spawn = spawn;
            this.source = source;
            this.controller = controller;
            modules = new List<AbilityModule>();

            this.cooldownTime = cooldownTime.DeepCopy();
            this.durationTime = durationTime.DeepCopy();
            this.maxCharges = maxCharges.DeepCopy();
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
            Level = 1;
            Charges = 1;

            DurationTimer = 0f;
            DurationActive = false;

            CooldownTimer = CooldownTime;

            for (int i = 0; i < modules.Count; i++)
            {
                modules[i].OnInitialization(controller, spawn, source, this);
            }
        }

        public void AddModule(AbilityModule module)
        {
            modules.Add(module);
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

            for (int i = 0; i < modules.Count; i++)
            {
                modules[i].Disable();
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

            for (int i = 0; i < modules.Count; i++)
            {
                modules[i].Update();
            }

            if (DurationActive)
            {
                UpdateActiveBase();
                UpdateActive();
            }
            else
            {
                UpdateInactive();
            }
        }

        public void LateUpdate()
        {
            for (int i = 0; i < modules.Count; i++)
            {
                modules[i].LateUpdate();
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

        private void UpdateInactive()
        {
            for (int i = 0; i < modules.Count; i++)
            {
                modules[i].UpdateInactive();
            }
        }

        private void UpdateActive()
        {
            for (int i = 0; i < modules.Count; i++)
            {
                modules[i].UpdateActive();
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

            Level += 1;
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

    public enum AbilityType
    {
        Primary,
        Secondary,
        Utility,
        Ultimate
    }
}