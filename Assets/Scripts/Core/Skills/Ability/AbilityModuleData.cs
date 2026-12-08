using System.Collections.Generic;
using System;

namespace Zeke.Abilities
{
    [Serializable]
    public abstract class AbilityModuleData
    {
        public abstract string Key { get; }

        public abstract AbilityModule CreateModule();

        public virtual void PopulateTokens(Dictionary<string, object> tokens) { }
    }
}