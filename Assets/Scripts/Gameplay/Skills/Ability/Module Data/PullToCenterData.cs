using UnityEngine;
using System;
using Zeke.Stats;
using System.Collections.Generic;

namespace Zeke.Abilities.Modules
{
    [Serializable]
    public class PullToCenterData : AbilityModuleData
    {
        [SerializeField] private StatConfig Radius;

        [field: SerializeField] public float Force { get; private set; }
        [field: SerializeField] public LayerMask HitLayers { get; private set; }

        [field: Space]

        [field: SerializeField] public bool ScaleWithDistance { get; private set; } = true;

        public override string Key => "pullToCenter";

        public override void PopulateTokens(Dictionary<string, object> tokens)
        {
            base.PopulateTokens(tokens);
            tokens["radius"] = Radius;
            tokens["force"] = Force;
        }

        public override AbilityModule CreateModule()
        {
            return new PullToCenter(this, Radius.Create());
        }
    }
}