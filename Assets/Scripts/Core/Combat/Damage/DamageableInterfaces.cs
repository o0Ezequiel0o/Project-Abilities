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

            public IReadOnlyList<IProcSource> ProcChainBranch { get; }

            public float FlatAccumulator { get; }
            public Stat Multiplier { get; }
        }

        public interface IModifiableDamageableEvent : IDamageableEvent
        {
            new public bool IsRejected { get; set; }
            new public float FlatAccumulator { get; set; }
        }

        //DAMAGE EVENT

        public interface IDamageEvent : IDamageableEvent
        {
            public float BaseDamage { get; }
            public float Damage { get; }

            public bool IsLethal { get; }
            public float ArmorPenetration { get; }
        }

        public interface IModifiableDamageEvent : IModifiableDamageableEvent, IDamageEvent
        {
            new public float ArmorPenetration { get; set; }
        }

        public interface IDamageEventResult : IDamageEvent
        {
            public float TotalDamageDealt { get; }
            public float GetDamageDealt(HealthType type);
            public IReadOnlyList<DamageTakenInfo> GetDamageDealt();
            public float OverflowDamage => Mathf.Max(0f, Damage - TotalDamageDealt);
            public float UncappedDamageDealt => TotalDamageDealt + OverflowDamage;

            public bool DeathBlow { get; }

            public DamageEventSnapshot GetSnapshot();
        }

        public interface IHitDamageEvent : IModifiableDamageEvent { }
        public interface IDealDamageEvent : IModifiableDamageEvent { }

        public interface IDealtDamageEvent : IDamageEventResult { }
        public interface IKillEvent : IDamageEventResult { }

        //HEAL EVENT

        public interface IHealEvent : IDamageableEvent
        {
            public float BaseHealing { get; }
            public float Healing { get; }
        }

        public interface IModifiableHealEvent : IModifiableDamageableEvent, IHealEvent { }

        public interface IHealEventResult : IHealEvent
        {
            public float TotalHealthHealed { get; }
            public float GetHealthHealed(HealthType type);
            public IReadOnlyList<HealthHealedInfo> GetHealthHealed();
            public float OverflowHealing => Mathf.Max(0f, Healing - TotalHealthHealed);
            public float UncappedHealing => TotalHealthHealed + OverflowHealing;

            public HealEventSnapshot GetSnapshot();
        }

        public interface IHitHealEvent : IModifiableHealEvent { }
        public interface IHealHealthEvent : IModifiableHealEvent { }
        public interface IHealedHealthEvent : IHealEventResult { }
    }
}