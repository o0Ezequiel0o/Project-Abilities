using System.Collections.Generic;
using UnityEngine;

namespace Zeke.DamageSystem
{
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
    public interface IPreHealHealthEvent : IModifiableHealEvent { }
    public interface IPostHealHealthEvent : IHealEventResult { }
}