using UnityEngine;
using System;
using Zeke.Stats;
using System.Collections.Generic;

namespace Zeke.Abilities.Modules
{
    [Serializable]
    public class RecoilData : AbilityModuleData
    {
        [SerializeField] private Stat force;
        [field: SerializeField] public Vector2 Direction { get; private set; }

        public override string Key => "recoil";

        public override void PopulateTokens(Dictionary<string, object> tokens)
        {
            base.PopulateTokens(tokens);
            tokens["force"] = force.Value;
            tokens["forcePerLevel"] = force.Increase;
        }

        public override AbilityModule CreateModule()
        {
            return new Recoil(this, force.DeepCopy());
        }
    }
}