using UnityEngine;
using Zeke.Stats;

namespace Zeke.Abilities.Modules
{
    public class ModuleTemplate : AbilityModule, IActiveTickableModule, IInactiveTickableModule, ILateTickableModule
    {
        private readonly ModuleTemplateData data;

        private readonly Stat value;

        public ModuleTemplate(ModuleTemplateData data, Stat value)
        {
            this.data = data;
            this.value = value;
        }

        public override void OnInitialization(AbilityController controller, Transform spawn, GameObject source, Ability ability, IModuleTicker ticker)
        {
            ticker.RegisterActiveTickable(this);
            ticker.RegisterInactiveTickable(this);
            ticker.RegisterLateTickable(this);
        }

        public override bool CanActivate() => true;
        public override bool CanUpgrade() => true;

        public override void Activate(bool holding) { }
        public override void Deactivate() { }

        public void Update() { }

        public void UpdateActive() => Update();
        public void UpdateInactive() => Update();

        public void LateUpdate() { }

        public override void Upgrade(int levels)
        {
            base.Upgrade(levels);
            value.Upgrade(levels);
            //Remember to upgrade all stats
        }

        public override void Destroy() { }
    }
}