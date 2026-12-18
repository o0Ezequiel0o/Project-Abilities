using System.Collections.Generic;
using UnityEngine;
using Zeke.Stats;

namespace Zeke.DamageSystem
{
    public partial class Damageable
    {
        public interface IDamageableEvent
        {
            public Damageable Receiver { get; }
            public GameObject SourceUser { get; }
            public GameObject SourceObject { get; }
            public Vector2 Direction { get; }
            public float ProcCoefficient { get; }

            public bool IsHit { get; }
            public bool IsRejected { get; }

            public float BaseValue { get; }
            public float Value { get; }

            public List<IProcSource> ProcChainBranch { get; }

            public float FlatAccumulator { get; }
            public Stat Multiplier { get; }
        }

        public interface IModifiableDamageableEvent : IDamageableEvent
        {
            new public bool IsRejected { get; set; }
            new public float FlatAccumulator { get; set; }
        }

        public interface IDamageEvent : IDamageableEvent
        {
            public bool IsLethal { get; }
            public float ArmorPenetration { get; }
        }

        public interface IModifiableDamageEvent : IModifiableDamageableEvent, IDamageEvent
        {
            new public float ArmorPenetration { get; set; }
        }

        public interface IHitDamageEvent : IModifiableDamageEvent { }
        public interface IDealDamageEvent : IModifiableDamageEvent { }

        public interface IDealtDamageEvent : IDamageEventResult { }
        public interface IKillEvent : IDamageEventResult { }

        public interface IHitHealEvent : IModifiableDamageableEvent { }
        public interface IHealHealthEvent : IModifiableDamageableEvent { }
        public interface IHealedHealthEvent : IHealEventResult { }

        public interface IDamageEventResult : IDamageEvent
        {
            // Results & State
            public float TotalDamageDealt { get; }
            public float GetDamageDealt(HealthType type);
            public IReadOnlyList<DamageTakenInfo> GetDamageDealt();
            public float OverflowDamage => Mathf.Max(0f, Value - TotalDamageDealt);
            public float UncappedDamageDealt => TotalDamageDealt + OverflowDamage;

            // Output
            public bool DeathBlow { get; }

            public DamageEventSnapshot GetSnapshot();
        }

        public interface IHealEventResult : IDamageableEvent
        {
            // Results & State
            public float TotalHealthHealed { get; }
            public float GetHealthHealed(HealthType type);
            public IReadOnlyList<HealthHealedInfo> GetHealthHealed();
            public float OverflowHealing => Mathf.Max(0f, Value - TotalHealthHealed);
            public float UncappedHealing => TotalHealthHealed + OverflowHealing;

            public HealEventSnapshot GetSnapshot();
        }
    }
}