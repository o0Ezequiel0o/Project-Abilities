using System.Collections.Generic;
using UnityEngine;
using VContainer;

namespace Zeke.Abilities.Modules
{
    public class ModuleGroup : AbilityModule
    {
        private readonly ModuleGroupData data;

        private readonly List<AbilityModule> modules;

        public ModuleGroup(ModuleGroupData data, List<AbilityModule> modules)
        {
            this.data = data;
            this.modules = modules;
        }

        public override void Inject(IObjectResolver resolver)
        {
            base.Inject(resolver);

            for (int i = 0; i < modules.Count; i++)
            {
                modules[i].Inject(resolver);
            }
        }

        public override void OnInitialization(AbilityController controller, Transform spawn, GameObject source, Ability ability)
        {
            for (int i = 0; i < modules.Count; i++)
            {
                modules[i].OnInitialization(controller, spawn, source, ability);
            }
        }

        public override void Activate(bool holding)
        {
            for (int i = 0; i < modules.Count; i++)
            {
                modules[i].Activate(holding);
            }
        }

        public override void Deactivate()
        {
            for (int i = 0; i < modules.Count; i++)
            {
                modules[i].Deactivate();
            }
        }

        public override bool CanActivate()
        {
            for (int i = 0; i < modules.Count; i++)
            {
                if (modules[i].CanActivate())
                {
                    return true;
                }
            }

            return false;
        }

        public override bool CanUpgrade()
        {
            for (int i = 0; i < modules.Count; i++)
            {
                if (modules[i].CanUpgrade())
                {
                    return true;
                }
            }

            return false;
        }

        public override void Update()
        {
            for (int i = 0; i < modules.Count; i++)
            {
                modules[i].Update();
            }
        }

        public override void UpdateActive()
        {
            for (int i = 0; i < modules.Count; i++)
            {
                modules[i].UpdateActive();
            }
        }

        public override void UpdateInactive()
        {
            for (int i = 0; i < modules.Count; i++)
            {
                modules[i].UpdateInactive();
            }
        }

        public override void LateUpdate()
        {
            for (int i = 0; i < modules.Count; i++)
            {
                modules[i].LateUpdate();
            }
        }

        public override void Upgrade(int levels)
        {
            for (int i = 0; i < modules.Count; i++)
            {
                modules[i].Upgrade(levels);
            }
        }

        public override void Destroy()
        {
            for (int i = 0; i < modules.Count; i++)
            {
                modules[i].Destroy();
            }
        }
    }
}