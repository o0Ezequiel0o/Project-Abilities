using UnityEngine;

namespace Zeke.Abilities.Modules
{
    public class UpgradePassive: AbilityModule
    {
        private readonly UpgradePassiveData data;

        private PassiveController passiveController;

        private bool hasRequiredComponents = true;

        public UpgradePassive(UpgradePassiveData data)
        {
            this.data = data;
        }

        public override void OnInitialization(AbilityController controller, Transform spawn, GameObject source, Ability ability, IModuleTicker ticker)
        {
            if (!source.TryGetComponent(out passiveController)) hasRequiredComponents = false;
        }

        public override bool CanActivate() => true;

        public override bool CanUpgrade() => true;

        public override void Activate(bool holding)
        {
            if (!hasRequiredComponents) return;

            if (passiveController.TryGetPassive(data.Passive, out IPassive passiveInstance))
            {
                passiveInstance.Upgrade(data.Levels);
            }
        }
    }
}