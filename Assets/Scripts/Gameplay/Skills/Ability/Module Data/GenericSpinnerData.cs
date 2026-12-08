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

        [SerializeField] protected Stat distance;
        [SerializeField] protected Stat amount;
        [SerializeField] protected Stat speed;

        public override string Key => "genericSpinner";

        public override void PopulateTokens(Dictionary<string, object> tokens)
        {
            base.PopulateTokens(tokens);
            tokens["distance"] = distance.Value;
            tokens["distancePerLevel"] = distance.Increase;
            tokens["amount"] = amount.Value;
            tokens["amountPerLevel"] = amount.Increase;
            tokens["speed"] = speed.Value;
            tokens["speedPerLevel"] = speed.Increase;
        }

        public override AbilityModule CreateModule()
        {
            return new GenericSpinner<T>(this, distance.DeepCopy(), amount.DeepCopy(), speed.DeepCopy());
        }
    }
}