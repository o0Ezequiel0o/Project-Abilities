using System.Collections.Generic;
using UnityEngine;
using System;
using Zeke.Stats;
using Zeke.DamageSystem;

namespace Zeke.Abilities.Modules.Characters
{
    [Serializable]
    public class OverclockData : AbilityModuleData
    {
        [field: SerializeField] public List<AbilityType> AffectedAbilities { get; private set; }

        [field: Header("Settings")]
        [field: SerializeField] public float TickDuration { get; private set; } = 1f;
        [field: SerializeField] public HealthType ShieldType { get; private set; }

        [field: Header("Recharge Boost")]
        [Tooltip("The base ratio bonus for recharge speed")]
        [SerializeField] private StatConfig baseRechargeRatioBoost = new StatConfig(0.09f, 0.01f, 0f, float.PositiveInfinity);
        [Tooltip("Recharge speed ratio gained per every shield usage ratio consumed")]
        [SerializeField] private StatConfig rechargeRatioPerShield = new StatConfig(0.1f, 0f, float.Epsilon, float.PositiveInfinity);

        [field: Header("Consumption")]
        [Tooltip("Shield consumption ratio per tick")]
        [SerializeField] private StatConfig shieldUsageRatio = new StatConfig(0.1f, 0f, 0f, float.PositiveInfinity);

        [field: Header("Shield Consumption Ramp up")]
        [field: SerializeField] public int RampUpStartTick { get; private set; } = 8;
        [field: SerializeField] public float UsageRampUpRatio { get; private set; } = 0.01f;

        [field: Header("Shield Consumption Damage")]
        [field: SerializeField] public float Penetration { get; private set; } = 1f;
        [field: SerializeField] public float ProcCoefficient { get; private set; } = 0f;

        public override string Key => "overclock";

        public override void PopulateTokens(Dictionary<string, object> tokens)
        {
            base.PopulateTokens(tokens);
            tokens["tickDuration"] = TickDuration;
            tokens["baseRechargeRatioBoost"] = baseRechargeRatioBoost;
            tokens["rechargeRatioPerShield"] = rechargeRatioPerShield;
            tokens["shieldUsageRatio"] = shieldUsageRatio;
            tokens["rampUpStartTick"] = RampUpStartTick;
            tokens["usageRampUpRatio"] = UsageRampUpRatio;
            tokens["penetration"] = Penetration;
            tokens["procCoefficient"] = ProcCoefficient;
            tokens["rampUpStartSecond"] = RampUpStartTick * TickDuration;
        }

        public override AbilityModule CreateModule()
        {
            return new Overclock(this, shieldUsageRatio.Create(), baseRechargeRatioBoost.Create(), rechargeRatioPerShield.Create());
        }
    }
}