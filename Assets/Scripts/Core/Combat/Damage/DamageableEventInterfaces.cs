using System.Collections.Generic;
using UnityEngine;
using Zeke.Stats;

namespace Zeke.DamageSystem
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
}