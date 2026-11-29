using UnityEngine;
using System;
using Zeke.Stats;

namespace Zeke.Abilities.Modules
{
    [Serializable]
    public class ModuleTemplateData : AbilityModuleData
    {
        [SerializeField] private Stat value;

        public override AbilityModule CreateModule()
        {
            return new ModuleTemplate(this, value.DeepCopy());
        }
    }
}