using UnityEngine;
using Zeke.UpgradeSystem;

namespace Zeke.Abilities.Modules
{
    public class UpgradeAbility : AbilityModule
    {
        private readonly UpgradeAbilityData data;

        private AbilityController controller;

        public UpgradeAbility(UpgradeAbilityData data)
        {
            this.data = data;
        }

        public override void OnInitialization(AbilityController controller, Transform spawn, GameObject source, Ability ability, IModuleTicker ticker)
        {
            this.controller = controller;
        }

        public override bool CanActivate() => true;

        public override bool CanUpgrade() => true;

        public override void Activate(bool holding)
        {
            IUpgradable upgradable = controller.GetAbilityTypeSlot(data.AbilityType);
            upgradable.Upgrade(data.Levels);
        }
    }
}