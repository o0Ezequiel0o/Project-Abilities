using System.Collections.Generic;
using UnityEngine;
using Zeke.Stats;

namespace Zeke.DamageSystem
{
    public partial class Damageable
    {
        public interface IDamageableEvent
        {
            // Context
            public Damageable Receiver { get; }
            public GameObject SourceUser { get; }
            public GameObject SourceObject { get; }
            public Vector2 Direction { get; }
            public float ProcCoefficient { get; }

            // Flags
            public bool IsHit { get; }
            public bool IsRejected { get; }
        }

        public interface IHitDamageEvent : IDamageableEvent
        {
            // Flags
            public bool IsLethal { get; }

            // Data
            public List<IProcSource> ProcChainBranch { get; }

            // Damage
            public float BaseDamage { get; }
            public float Damage { get; }

            // Modifiers
            public float FlatAccumulator { get; set; }
            public Stat Multiplier { get; }
            public float ArmorPenetration { get; set; }
        }

        public interface IDealDamageEvent : IDamageableEvent
        {
            // Flags
            public bool IsLethal { get; }

            // Data
            public List<IProcSource> ProcChainBranch { get; }

            // Damage
            public float BaseDamage { get; }
            public float Damage { get; }

            // Modifiers
            public float FlatAccumulator { get; set; }
            public Stat Multiplier { get; }
            public float ArmorPenetration { get; set; }
        }

        public interface IDealtDamageEvent : IDamageableEvent
        {
            // Flags
            public bool IsLethal { get; }

            // Data
            public List<IProcSource> ProcChainBranch { get; }

            // Damage
            public float BaseDamage { get; }
            public float Damage { get; }

            // Modifiers
            public float FlatAccumulator { get; }
            public Stat Multiplier { get; }
            public float ArmorPenetration { get; }

            // Results & State
            public float TotalDamageDealt { get; }
            public float GetDamageDealt(HealthType type);
            public IReadOnlyList<DamageTakenInfo> GetDamageDealt();
            public float OverflowDamage => Mathf.Max(0f, Damage - TotalDamageDealt);
            public float UncappedDamageDealt => TotalDamageDealt + OverflowDamage;

            // Output
            public bool DeathBlow { get; }
        }

        public interface IKillEvent : IDamageableEvent
        {
            // Flags
            public bool IsLethal { get; }

            // Data
            public List<IProcSource> ProcChainBranch { get; }

            // Damage
            public float BaseDamage { get; }
            public float Damage { get; }

            // Modifiers
            public float FlatAccumulator { get; }
            public Stat Multiplier { get; }
            public float ArmorPenetration { get; }

            // Results & State
            public float TotalDamageDealt { get; }
            public float GetDamageDealt(HealthType type);
            public IReadOnlyList<DamageTakenInfo> GetDamageDealt();
            public float OverflowDamage => Mathf.Max(0f, Damage - TotalDamageDealt);
            public float UncappedDamageDealt => TotalDamageDealt + OverflowDamage;

            // Output
            public bool DeathBlow { get; }
        }

        public interface IDamageEvent : IDamageableEvent
        {
            // Flags
            public bool IsLethal { get; }

            // Data
            public List<IProcSource> ProcChainBranch { get; }

            // Damage
            public float BaseDamage { get; }
            public float Damage { get; }

            // Modifiers
            public float FlatAccumulator { get; }
            public Stat Multiplier { get; }
            public float ArmorPenetration { get; }

            // Results & State
            public float TotalDamageDealt { get; }
            public float GetDamageDealt(HealthType type);
            public IReadOnlyList<DamageTakenInfo> GetDamageDealt();
            public float OverflowDamage => Mathf.Max(0f, Damage - TotalDamageDealt);
            public float UncappedDamageDealt => TotalDamageDealt + OverflowDamage;

            // Output
            public bool DeathBlow { get; }

            public DamageEventSnapshot GetSnapshot();
        }

        public interface IHitHealEvent : IDamageableEvent
        {
            // Data
            public List<IProcSource> ProcChainBranch { get; }

            // Damage
            public float BaseHealing { get; }
            public float Healing { get; }

            // Modifiers
            public float FlatAccumulator { get; set; }
            public Stat Multiplier { get; }
        }

        public interface IHealHealthEvent : IDamageableEvent
        {
            // Data
            public List<IProcSource> ProcChainBranch { get; }

            // Damage
            public float BaseHealing { get; }
            public float Healing { get; }

            // Modifiers
            public float FlatAccumulator { get; set; }
            public Stat Multiplier { get; }
        }

        public interface IHealedHealthEvent : IDamageableEvent
        {
            // Data
            public List<IProcSource> ProcChainBranch { get; }

            // Damage
            public float BaseHealing { get; }
            public float Healing { get; }

            // Modifiers
            public float FlatAccumulator { get; }
            public Stat Multiplier { get; }

            // Results & State
            public float TotalHealthHealed { get; }
            public float GetHealthHealed(HealthType type);
            public IReadOnlyList<HealthHealedInfo> GetHealthHealed();
            public float OverflowHealing => Mathf.Max(0f, Healing - TotalHealthHealed);
            public float UncappedHealing => TotalHealthHealed + OverflowHealing;
        }

        public interface IHealEvent : IDamageableEvent
        {
            // Data
            public List<IProcSource> ProcChainBranch { get; }

            // Damage
            public float BaseHealing { get; }
            public float Healing { get; }

            // Modifiers
            public float FlatAccumulator { get; }
            public Stat Multiplier { get; }

            // Results & State
            public float TotalHealthHealed { get; }
            public float GetHealthHealed(HealthType type);
            public IReadOnlyList<HealthHealedInfo> GetHealthHealed();
            public float OverflowHealing => Mathf.Max(0f, Healing - TotalHealthHealed);
            public float UncappedHealing => TotalHealthHealed + OverflowHealing;

            public HealEventSnapshot GetSnapshot();
        }
    }
}