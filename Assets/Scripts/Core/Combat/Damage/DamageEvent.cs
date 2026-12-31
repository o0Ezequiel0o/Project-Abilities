using System.Collections.Generic;
using UnityEngine;
using Zeke.Stats;

namespace Zeke.DamageSystem
{
    /// <summary>
    /// Pooled damage event instance executed through <see cref="DamageableEventPool"/>.
    /// Returned references stay valid through the frame they were created and the following frame until <c>LateUpdate</c>.<br/>
    /// Call <see cref="GetSnapshot"/> to store data across multiple frames.
    /// </summary>
    public class DamageEvent : IDamageEventResult, IPostDealDamageEvent, IPreDealDamageEvent, IKillEvent, IHitDamageEvent
    {
        // Context
        public Damageable Receiver { get; private set; }
        public DamageableEventSource Source { get; private set; }
        public Vector2 Direction { get; private set; }
        public float ProcCoefficient { get; private set; }

        // Flags
        public bool IsHit { get; private set; }
        public bool IsLethal { get; private set; }
        public bool IsRejected { get; set; }

        // Data
        public IReadOnlyList<IProcSource> ProcChainBranch => procChainBranch;

        // Damage
        public float BaseDamage { get; private set; }
        public float Damage { get; private set; }

        //Modifiers
        public float FlatAccumulator { get; set; }
        public Stat Multiplier { get; private set; } = new Stat(1f, 0f, 0f, float.PositiveInfinity);

        public float ArmorPenetration
        {
            get => Mathf.Clamp(field, -1f, 1f);
            set;
        }

        // Results & State
        public float TotalDamageDealt { get; private set; }

        // Output
        public bool DeathBlow { get; private set; }

        private DamageableEventListener damageEventListener;
        private bool isDamageEventListener = false;

        private readonly DamageableEventPool pool;

        private readonly List<DamageTakenInfo> damageTaken = new List<DamageTakenInfo>();
        private readonly List<IProcSource> procChainBranch = new List<IProcSource>();

        public DamageEvent(DamageableEventPool pool)
        {
            this.pool = pool;
        }

        public DamageEvent Initialize(DamageInfo damageInfo, Damageable receiver, DamageableEventSource source, IReadOnlyList<IProcSource> procChain)
        {
            IsHit = damageInfo.hit;
            IsLethal = damageInfo.lethal;

            damageTaken.Clear();
            procChainBranch.Clear();

            if (procChain != null)
            {
                procChainBranch.AddRange(procChain);
            }

            Damage = damageInfo.baseDamage;
            BaseDamage = damageInfo.baseDamage;
            ProcCoefficient = damageInfo.procCoefficient;
            ArmorPenetration = damageInfo.armorPenetration;

            Direction = damageInfo.direction;

            Receiver = receiver;
            Source = source;

            TotalDamageDealt = 0f;

            IsRejected = false;
            DeathBlow = false;

            FlatAccumulator = 0f;

            damageEventListener = null;
            isDamageEventListener = false;

            Multiplier.Clear();

            return this;
        }

        public void Execute()
        {
            try
            {
                if (Receiver == null || !Receiver.IsAlive || Receiver.MarkedForDeath) return;

                isDamageEventListener = Source.dealer != null && Source.dealer.TryGetComponent(out damageEventListener);

                Receiver.onDamageEvent?.Invoke(this);

                if (Receiver.Immune) HandleImmunityState();

                if (IsRejected) return;

                if (IsHit) HandleOnHitEvents();

                if (IsRejected) return;

                HandlePreDamageEvents();

                if (IsRejected || Damage <= 0f) return;

                HandleDamage();

                if (TotalDamageDealt <= 0f) return;

                if (!Receiver.MarkedForDeath && Receiver.CurrentHealth <= 0f)
                {
                    DeathBlow = true;
                    Receiver.MarkedForDeath = true;
                }

                HandlePostDamageEvents();

                if (!Receiver.MarkedForDeath || !Receiver.IsAlive) return;

                Receiver.IsAlive = false;
                HandleDeathEvents();
            }
            finally
            {
                if (pool != null)
                {
                    pool.ReturnDamageNextFrame(this);
                }
            }
        }

        public float GetDamageDealt(HealthType type)
        {
            for (int i = 0; i < damageTaken.Count; i++)
            {
                if (damageTaken[i].layer.Type == type)
                {
                    return damageTaken[i].damage;
                }
            }

            return 0f;
        }

        public IReadOnlyList<DamageTakenInfo> GetDamageDealt() => damageTaken;

        public DamageEventSnapshot GetSnapshot()
        {
            return new DamageEventSnapshot(Receiver, Source, Direction, ProcCoefficient, IsHit, IsLethal, IsRejected,
                new List<IProcSource>(ProcChainBranch), BaseDamage, Damage, FlatAccumulator, Multiplier.Value, ArmorPenetration,
                new List<DamageTakenInfo>(damageTaken), DeathBlow);
        }

        private void HandleImmunityState()
        {
            IsRejected = true;
            TotalDamageDealt = 0f;
        }

        private float HandleDamage()
        {
            Damage = Mathf.Max(0f, (Damage + FlatAccumulator) * Multiplier.Value);
            Damage = Receiver.CalculateDamage(Damage, ArmorPenetration);

            Receiver.TakeDamage(Damage, IsLethal, damageTaken);

            for (int i = 0; i < damageTaken.Count; i++)
            {
                TotalDamageDealt += damageTaken[i].damage;
            }

            return TotalDamageDealt;
        }

        private void HandlePreDamageEvents()
        {
            if (Damage <= 0f) return;

            if (isDamageEventListener)
            {
                damageEventListener.CallPreDealDamageEvent(this);
            }

            if (Damage <= 0f) return;

            Receiver.onPreTakeDamage?.Invoke(this);
        }

        private void HandlePostDamageEvents()
        {
            Receiver.onPostTakeDamage?.Invoke(this);

            if (isDamageEventListener)
            {
                damageEventListener.CallPostDealDamageEvent(this);
            }
        }

        private void HandleOnHitEvents()
        {
            Receiver.onHitTaken?.Invoke(this);

            if (isDamageEventListener)
            {
                damageEventListener.CallHitEvent(this);
            }
        }

        private void HandleDeathEvents()
        {
            Receiver.onDeath?.Invoke(this);

            if (isDamageEventListener)
            {
                damageEventListener.CallKillEvent(this);
            }
        }
    }
}