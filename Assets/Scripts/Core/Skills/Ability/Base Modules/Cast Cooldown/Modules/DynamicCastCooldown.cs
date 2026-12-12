using UnityEngine;
using Zeke.Stats;

namespace Zeke.Abilities.Modules
{
    public class DynamicCastCooldown : AbilityModule, IActiveTickableModule, IInactiveTickableModule
    {
        private readonly DynamicCastCooldownData data;

        private readonly Stat cooldown;

        private float CooldownTime => cooldown.Value * controller.AbilityTypeSlots[ability.Type].CooldownMultiplier.Value;
        private float RechargeSpeed => controller.AbilityTypeSlots[ability.Type].RechargeSpeed.Value;

        private AbilityController controller;
        private Ability ability;

        private float timer = 0f;

        public DynamicCastCooldown(DynamicCastCooldownData data, Stat cooldown)
        {
            this.data = data;
            this.cooldown = cooldown;
        }

        public override void OnInitialization(AbilityController controller, Transform spawn, GameObject source, Ability ability, IModuleTicker ticker)
        {
            this.controller = controller;
            this.ability = ability;
            timer = cooldown.Value;

            ticker.RegisterActiveTickable(this);
            ticker.RegisterInactiveTickable(this);
        }

        public override bool CanActivate() => timer > CooldownTime;

        public override bool CanUpgrade() => true;

        public override void Activate(bool holding)
        {
            timer = 0f;
        }

        public override void Upgrade(int levels)
        {
            cooldown.Upgrade(levels);
        }

        public void UpdateActive() => Update();
        public void UpdateInactive() => Update();

        private void Update()
        {
            timer += Time.deltaTime * RechargeSpeed;
        }
    }
}