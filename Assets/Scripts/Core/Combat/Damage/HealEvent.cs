using System.Collections.Generic;
using UnityEngine;
using Zeke.Stats;

namespace Zeke.DamageSystem
{
    /// <summary>
    /// Pooled heal event instance executed through <see cref="DamageableEventPool"/>.
    /// Returned references stay valid through the frame they were created and the following frame until <c>LateUpdate</c>.<br/>
    /// Call <see cref="GetSnapshot"/> to store data across multiple frames.
    /// </summary>
    public class HealEvent : IHealEventResult, IPostHealHealthEvent, IPreHealHealthEvent, IHitHealEvent
    {
        // Context
        public Damageable Receiver { get; private set; }
        public DamageableEventSource Source { get; private set; }
        public Vector2 Direction { get; private set; }
        public float ProcCoefficient { get; private set; }

        // Flags
        public bool IsHit { get; private set; }
        public bool IsRejected { get; set; }

        // Data
        public IReadOnlyList<IProcSource> ProcChainBranch => procChainBranch;

        // Damage
        public float BaseHealing { get; private set; }
        public float Healing { get; private set; }

        //Modifiers
        public float FlatAccumulator { get; set; }
        public Stat Multiplier { get; private set; } = new Stat(1f, 0f, 0f, float.PositiveInfinity);

        // Results & State
        public float TotalHealthHealed { get; private set; }

        private DamageableEventListener healEventListener;
        private bool isHealEventListener = false;

        private readonly DamageableEventPool pool;

        private readonly List<HealthHealedInfo> healthHealed = new List<HealthHealedInfo>();
        private readonly List<IProcSource> procChainBranch = new List<IProcSource>();

        private HealthType targetHealth;

        public HealEvent(DamageableEventPool pool)
        {
            this.pool = pool;
        }

        public HealEvent Initialize(HealInfo healInfo, Damageable receiver, DamageableEventSource source, List<IProcSource> procChain)
        {
            IsHit = healInfo.hit;

            healthHealed.Clear();
            procChainBranch.Clear();

            if (procChain != null)
            {
                procChainBranch.AddRange(procChain);
            }

            Healing = healInfo.baseHealing;
            BaseHealing = healInfo.baseHealing;
            ProcCoefficient = healInfo.procCoefficient;

            Direction = healInfo.direction;

            Receiver = receiver;
            Source = source;

            TotalHealthHealed = 0f;
            IsRejected = false;

            FlatAccumulator = 0f;

            healEventListener = null;
            isHealEventListener = false;

            targetHealth = healInfo.targetHealth;

            Multiplier.Clear();

            return this;
        }

        public void Execute()
        {
            try
            {
                if (Receiver == null || !Receiver.IsAlive || Receiver.MarkedForDeath) return;

                isHealEventListener = Source.dealer != null && Source.dealer.TryGetComponent(out healEventListener);

                Receiver.onHealEvent?.Invoke(this);

                if (IsRejected) return;

                if (IsHit) HandleOnHitEvents();

                if (IsRejected) return;

                HandlePreHealingEvents();

                if (IsRejected || Healing <= 0f) return;

                float healthHealed = HandleHealing();

                if (healthHealed <= 0f) return;

                HandlePostHealingEvents();
            }
            finally
            {
                if (pool != null)
                {
                    pool.ReturnHealNextFrame(this);
                }
            }
        }

        public float GetHealthHealed(HealthType type)
        {
            for (int i = 0; i < healthHealed.Count; i++)
            {
                if (healthHealed[i].layer.Type == type)
                {
                    return healthHealed[i].healed;
                }
            }

            return 0f;
        }

        public IReadOnlyList<HealthHealedInfo> GetHealthHealed() => healthHealed;

        public HealEventSnapshot GetSnapshot()
        {
            return new HealEventSnapshot(Receiver, Source, Direction, ProcCoefficient, IsHit, IsRejected, new List<IProcSource>(ProcChainBranch), BaseHealing, Healing, FlatAccumulator, 
                Multiplier.Value, TotalHealthHealed, new List<HealthHealedInfo>(healthHealed));
        }

        private float HandleHealing()
        {
            Healing = Mathf.Max(0f, (Healing + FlatAccumulator) * Multiplier.Value);
            Healing = Receiver.CalculateHealing(Healing);

            Receiver.ReceiveHealing(Healing, healthHealed, targetHealth);

            for (int i = 0; i < healthHealed.Count; i++)
            {
                TotalHealthHealed += healthHealed[i].healed;
            }

            return TotalHealthHealed;
        }

        private void HandlePreHealingEvents()
        {
            if (Healing <= 0f) return;

            if (isHealEventListener)
            {
                healEventListener.CallPreHealHealthEvent(this);
            }

            if (Healing <= 0f) return;

            Receiver.onPreReceiveHealth?.Invoke(this);
        }

        private void HandlePostHealingEvents()
        {
            Receiver.onPostReceiveHealth?.Invoke(this);

            if (isHealEventListener)
            {
                healEventListener.CallPostHealHealthEvent(this);
            }
        }

        private void HandleOnHitEvents()
        {
            Receiver.onHealHitTaken?.Invoke(this);

            if (isHealEventListener)
            {
                healEventListener.CallHealHitEvent(this);
            }
        }
    }
}