using UnityEngine;
using Zeke.Stats;

namespace Zeke.Abilities.Modules
{
    public class BaseCastCooldown : AbilityModule, IActiveTickableModule, IInactiveTickableModule
    {
        private readonly BaseCastCooldownData data;

        private readonly Stat cooldown;

        private float timer = 0f;

        public BaseCastCooldown(BaseCastCooldownData data, Stat cooldown)
        {
            this.data = data;
            this.cooldown = cooldown;
        }

        public override void OnInitialization(AbilityController controller, Transform spawn, GameObject source, Ability ability, IModuleTicker ticker)
        {
            timer = cooldown.Value;

            ticker.RegisterActiveTickable(this);
            ticker.RegisterInactiveTickable(this);
        }

        public override bool CanActivate() => timer > cooldown.Value;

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
            timer += Time.deltaTime;
        }
    }
}