using UnityEngine;
using System;
using Zeke.Stats;
using System.Collections.Generic;

namespace Zeke.Abilities.Modules
{
    [Serializable]
    public class CastTowardClosestData : AbilityModuleData
    {
        [SerializeReferenceDropdown, SerializeReference] private AbilityModuleData module;
        [field: SerializeField] public bool AlwaysCast { get; private set; }
        [field: SerializeField] public Vector2 Offset { get; private set; }

        [field: Space]

        [field: SerializeField] public LayerMask TargetLayer { get; private set; }
        [SerializeField] private Stat targetRadius;

        public override string Key => "castTowardsClosest";

        public override void PopulateTokens(Dictionary<string, object> tokens)
        {
            tokens["offset"] = Offset;
            tokens["targetRadius"] = targetRadius.Value;
            tokens["targetRadiusPerLevel"] = targetRadius.Increase;

            if (module == null) return;

            Dictionary<string, object> childTokens = new Dictionary<string, object>();
            module.PopulateTokens(childTokens);
            tokens[module.Key] = childTokens;
        }

        public override AbilityModule CreateModule()
        {
            return new CastTowardClosest(this, module.CreateModule(), targetRadius.DeepCopy());
        }
    }
}