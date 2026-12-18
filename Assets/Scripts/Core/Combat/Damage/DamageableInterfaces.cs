using System.Collections.Generic;
using UnityEngine;
using Zeke.Stats;

namespace Zeke.DamageSystem
{
    public partial class Damageable
    {
        public interface IHitDamageEvent
        {
            // Context
            public Damageable Receiver { get; }
            public GameObject SourceUser { get; }
            public GameObject SourceObject { get; }
            public Vector2 Direction { get; }
            public float ProcCoefficient { get; }

            // Flags
            public bool IsHit { get; }
            public bool IsLethal { get; }
            public bool IgnoresShield { get; }
            public bool IsRejected { get; set; }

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

        public interface IDealDamageEvent
        {
            // Context 
            public Damageable Receiver { get; }
            public GameObject SourceUser { get; }
            public GameObject SourceObject { get; }
            public Vector2 Direction { get; }
            public float ProcCoefficient { get; }

            // Flags
            public bool IsHit { get; }
            public bool IsLethal { get; }
            public bool IgnoresShield { get; }
            public bool IsRejected { get; set; }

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

        public interface IDealtDamageEvent
        {
            // Context
            public Damageable Receiver { get; }
            public GameObject SourceUser { get; }
            public GameObject SourceObject { get; }
            public Vector2 Direction { get; }
            public float ProcCoefficient { get; }

            // Flags
            public bool IsHit { get; }
            public bool IsLethal { get; }
            public bool IgnoresShield { get; }
            public bool IsRejected { get; }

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

        public interface IKillEvent
        {
            // Context
            public Damageable Receiver { get; }
            public GameObject SourceUser { get; }
            public GameObject SourceObject { get; }
            public Vector2 Direction { get; }
            public float ProcCoefficient { get; }

            // Flags
            public bool IsHit { get; }
            public bool IsLethal { get; }
            public bool IgnoresShield { get; }
            public bool IsRejected { get; }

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

        public interface IDamageEvent
        {
            // Context
            public Damageable Receiver { get; }
            public GameObject SourceUser { get; }
            public GameObject SourceObject { get; }
            public Vector2 Direction { get; }
            public float ProcCoefficient { get; }

            // Flags
            public bool IsHit { get; }
            public bool IsLethal { get; }
            public bool IgnoresShield { get; }
            public bool IsRejected { get; }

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

        public interface IHitHealEvent
        {
            // Context
            public Damageable Receiver { get; }
            public GameObject SourceUser { get; }
            public GameObject SourceObject { get; }
            public Vector2 Direction { get; }
            public float ProcCoefficient { get; }

            // Flags
            public bool IsHit { get; }
            public bool IsRejected { get; set; }

            // Data
            public List<IProcSource> ProcChainBranch { get; }

            // Damage
            public float BaseHealing { get; }
            public float Healing { get; }

            // Modifiers
            public float FlatAccumulator { get; set; }
            public Stat Multiplier { get; }
        }

        public interface IHealHealthEvent
        {
            // Context 
            public Damageable Receiver { get; }
            public GameObject SourceUser { get; }
            public GameObject SourceObject { get; }
            public Vector2 Direction { get; }
            public float ProcCoefficient { get; }

            // Flags
            public bool IsHit { get; }
            public bool IsRejected { get; set; }

            // Data
            public List<IProcSource> ProcChainBranch { get; }

            // Damage
            public float BaseHealing { get; }
            public float Healing { get; }

            // Modifiers
            public float FlatAccumulator { get; set; }
            public Stat Multiplier { get; }
        }

        public interface IHealedHealthEvent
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

        public interface IHealEvent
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