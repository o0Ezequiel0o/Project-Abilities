using UnityEngine;
using System;
using System.Collections.Generic;

namespace Zeke.Abilities.Modules
{
    [Serializable]
    public class CastOffsetData : AbilityModuleData
    {
        [field: SerializeField] public Vector2 Offset { get; private set; }
        [field: SerializeField] public float Angle { get; private set; }
        [SerializeReference, SerializeReferenceDropdown] private AbilityModuleData module;

        public override string Key => "castOffset";

        public override void PopulateTokens(Dictionary<string, object> tokens)
        {
            base.PopulateTokens(tokens);
            tokens["offset"] = Offset;
            tokens["angle"] = Angle;

            if (module == null) return;

            Dictionary<string, object> childTokens = new Dictionary<string, object>();
            module.PopulateTokens(childTokens);
            tokens[module.Key] = childTokens;
        }

        public override AbilityModule CreateModule()
        {
            return new CastOffset(this, module.CreateModule());
        }
    }
}