using UnityEngine;
using System;
using Zeke.Stats;
using System.Collections.Generic;

using static Zeke.Abilities.Modules.Reload;

namespace Zeke.Abilities.Modules
{
    [Serializable]
    public class ReloadData : AbilityModuleData
    {
        [SerializeReferenceDropdown, SerializeReference] private ReloadStrategyData strategy;

        public override string Key => "reload";

        public override void PopulateTokens(Dictionary<string, object> tokens)
        {
            base.PopulateTokens(tokens);
            strategy?.PopulateTokens(tokens);
        }

        [Serializable]
        public abstract class ReloadStrategyData
        {
            [field: SerializeField] public AbilityType AbilityType { get; private set; }
            [SerializeField] protected Stat chargesAmount;

            public virtual void PopulateTokens(Dictionary<string, object> tokens)
            {
                tokens["chargesAmount"] = chargesAmount.Value;
                tokens["chargesAmountPerLevel"] = chargesAmount.Increase;
            }

            public abstract ReloadStrategy CreateStrategy();
        }

        public override AbilityModule CreateModule()
        {
            return new Reload(this, strategy.CreateStrategy());
        }

        [Serializable]
        public class OnCastData : ReloadStrategyData
        {
            public override void PopulateTokens(Dictionary<string, object> tokens)
            {
                base.PopulateTokens(tokens);
            }

            public override ReloadStrategy CreateStrategy()
            {
                return new OnCast(this, chargesAmount.DeepCopy());
            }
        }

        [Serializable]
        public class OnDurationEndData : ReloadStrategyData
        {
            public override void PopulateTokens(Dictionary<string, object> tokens)
            {
                base.PopulateTokens(tokens);
            }

            public override ReloadStrategy CreateStrategy()
            {
                return new OnDurationEnd(this, chargesAmount.DeepCopy());
            }
        }

        [Serializable]
        public class WhileActiveData : ReloadStrategyData
        {
            public override void PopulateTokens(Dictionary<string, object> tokens)
            {
                base.PopulateTokens(tokens);
            }

            public override ReloadStrategy CreateStrategy()
            {
                return new WhileActive(this, chargesAmount.DeepCopy());
            }
        }
    }
}