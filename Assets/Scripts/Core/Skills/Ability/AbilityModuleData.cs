using System.Collections.Generic;
using UnityEngine;
using System;

namespace Zeke.Abilities
{
    [Serializable]
    public abstract class AbilityModuleData
    {
        [SerializeField] private string name;

        public string Name => name;

        public virtual string Key => "None"; //public abstract string Key { get; }

        public abstract AbilityModule CreateModule();

        public virtual void PopulateTokens(Dictionary<string, object> tokens) { }
    }
}