using System.Collections.Generic;
using UnityEngine;

namespace Zeke.DamageSystem
{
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
    public interface IPreDealDamageEvent : IModifiableDamageEvent { }

    public interface IPostDealDamageEvent : IDamageEventResult { }
    public interface IKillEvent : IDamageEventResult { }
}