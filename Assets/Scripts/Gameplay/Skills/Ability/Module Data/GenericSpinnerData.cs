using UnityEngine;
using System;
using Zeke.Stats;
using System.Collections.Generic;

namespace Zeke.Abilities.Modules
{
    [Serializable]
    public class GenericSpinnerData<T> : AbilityModuleData where T : Component
    {
        [field: SerializeField] public GameObject Prefab { get; private set; }

        [Space]

        [SerializeField] protected StatConfig distance;
        [SerializeField] protected StatConfig amount;
        [SerializeField] protected StatConfig speed;

        public override string Key => "genericSpinner";

        public override void PopulateTokens(Dictionary<string, object> tokens)
        {
            base.PopulateTokens(tokens);
            tokens["distance"] = distance;
            tokens["amount"] = amount;
            tokens["speed"] = speed;
        }

        public override AbilityModule CreateModule()
        {
            return new GenericSpinner<T>(this, distance.Create(), amount.Create(), speed.Create());
        }
    }
}