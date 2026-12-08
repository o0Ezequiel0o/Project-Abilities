using UnityEngine;
using System;
using System.Collections.Generic;

namespace Zeke.Abilities.Modules
{
    [Serializable]
    public class DashData : AbilityModuleData
    {
        [field: SerializeField] public float JumpForce { get; private set; }
        [field: SerializeField] public Vector2 Direction { get; private set; }

        public override string Key => "dash";

        public override void PopulateTokens(Dictionary<string, object> tokens)
        {
            base.PopulateTokens(tokens);
            tokens["jumpForce"] = JumpForce;
            tokens["direction"] = Direction;
        }

        public override AbilityModule CreateModule()
        {
            return new Dash(this);
        }
    }
}