using UnityEngine;
using Zeke.Stats;

namespace Zeke.Abilities.Modules
{
    public abstract class RechargeType
    {
        protected GameObject source;
        protected AbilityController controller;

        protected Stat CastSpeed { get; private set; }

        private Ability ability;

        public virtual void OnInitialization(AbilityController controller, GameObject source, Ability ability)
        {
            this.source = source;
            this.ability = ability;
            this.controller = controller;
            CastSpeed = controller.AbilityTypeSlots[ability.Type].RechargeSpeed;
        }

        public virtual void Activate() { }
        public virtual void Deactivate() { }

        public abstract bool CanActivate();
        public abstract bool CanUpgrade();

        public virtual void UpdateDuration() { }

        public virtual void Destroy() { }
        public virtual void Upgrade(int levels) { }

        protected void UpdateCooldown(float value, ValueType valueType)
        {
            if (ability.Charges == ability.MaxCharges) return;

            value = GetCooldownReductionAmount(value, valueType);
            ability.SetCooldownTimer(ability.CooldownTimer + value);
        }

        private float GetCooldownReductionAmount(float amount, ValueType valueType)
        {
            return valueType switch
            {
                ValueType.Flat => amount,
                ValueType.Ratio => ability.CooldownTime * amount,
                _ => 0f,
            };
        }
    }
}