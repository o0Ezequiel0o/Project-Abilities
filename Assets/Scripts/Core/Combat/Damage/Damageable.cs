using System;
using System.Collections.Generic;
using UnityEngine;
using VContainer;
using Zeke.Collections;
using Zeke.Stats;
using Zeke.UpgradeSystem;
using static Zeke.Stats.Stat;

namespace Zeke.DamageSystem
{
    public partial class Damageable : MonoBehaviour, IUpgradable
    {
        [field: Header("Global Settings")]
        [field: SerializeField] public DamageableSettings Settings { get; private set; }

        [field: Header("Stats")]
        [field: SerializeField] public Stat MaxHealth { get; private set; }
        [field: SerializeField] public Stat MaxShield { get; private set; }
        [field: SerializeField] public Stat HealthRegen { get; private set; }
        [field: SerializeField] public Stat ShieldRegen { get; private set; }
        [field: SerializeField] public Stat Armor { get; private set; }
        [field: Space]
        [field: SerializeField] public Stat DamageReceivedMultiplier { get; private set; }
        [field: SerializeField] public Stat HealingReceivedMultiplier { get; private set; }
        [field: SerializeField] public Stat ShieldReceivedMultiplier { get; private set; }

        public float Health
        {
            get => _health;
            set => _health = Mathf.Clamp(value, 0f, MaxHealth.Value);
        }

        public float Shield
        {
            get => _shield;
            set => _shield = Mathf.Clamp(value, 0f, MaxShield.Value);
        }

        public float CombinedHealth => Health + Shield;

        public bool IsAlive { get; private set; }
        public bool MarkedForDeath { get; private set; }

        /// <summary> Called when hit, before any condition. </summary>
        public readonly OrderedAction<DamageEvent> onDamageEvent = new OrderedAction<DamageEvent>();
        /// <summary> Called when healed, before any condition. </summary>
        public readonly OrderedAction<HealEvent> onHealEvent = new OrderedAction<HealEvent>();

        public readonly OrderedAction<IDealDamageEvent> onTakeDamage = new OrderedAction<IDealDamageEvent>();
        public readonly OrderedAction<IDealtDamageEvent> onTakenDamage = new OrderedAction<IDealtDamageEvent>();
        public readonly OrderedAction<IHealHealthEvent> onReceiveHealth = new OrderedAction<IHealHealthEvent>();
        public readonly OrderedAction<IHealedHealthEvent> onReceivedHealth = new OrderedAction<IHealedHealthEvent>();

        public readonly OrderedAction<IHitDamageEvent> onHitTaken = new OrderedAction<IHitDamageEvent>();
        public readonly OrderedAction<IHitHealEvent> onHealHitTaken = new OrderedAction<IHitHealEvent>();

        public readonly OrderedAction<IKillEvent> onDeath = new OrderedAction<IKillEvent>();

        public event Action<Damageable> OnDespawn;
        public event Action OnAnyHealthUpdate;

        public bool Immune => immunitySources.Count > 0;

        private readonly HashSet<ImmunitySourceID> immunitySources = new HashSet<ImmunitySourceID>();

        private float _health = 0f;
        private float _shield = 0f;

        private float regenTimer = 0f;

        private DamageableEventPool damageableEventPool;

        public class ImmunitySourceID { }

        public static float CalculateDamageReduction(float armorValue)
        {
            return CalculateDamageReduction(armorValue, 0f);
        }

        public static float CalculateDamageReduction(float armorValue, float armorPenValue)
        {
            float damageReduction = armorValue / (100 + Mathf.Abs(armorValue));

            if (damageReduction > 0)
            {
                damageReduction *= 1 - armorPenValue;
            }

            return damageReduction;
        }

        [Inject]
        public void Construct(DamageableEventPool damageableEventPool)
        {
            this.damageableEventPool = damageableEventPool;
        }

        public IDamageEvent DealDamage(DamageInfo damageInfo)
        {
            return DealDamage(damageableEventPool.GetDamage(damageInfo, this, null, null, new List<IProcSource>()));
        }

        public IDamageEvent DealDamage(DamageInfo damageInfo, GameObject sourceUser, GameObject sourceObject)
        {
            return DealDamage(damageableEventPool.GetDamage(damageInfo, this, sourceUser, sourceObject, new List<IProcSource>()));
        }

        public IDamageEvent DealDamage(DamageInfo damageInfo, GameObject sourceUser, GameObject sourceObject, List<IProcSource> procChain)
        {
            return DealDamage(damageableEventPool.GetDamage(damageInfo, this, sourceUser, sourceObject, procChain));
        }

        public IDamageEvent DealDamage(DamageEvent damageEvent)
        {
            damageEvent.Execute();
            return damageEvent;
        }

        public IHealEvent GiveHealing(HealInfo healInfo)
        {
            return GiveHealing(damageableEventPool.GetHeal(healInfo, null, null, null, new List<IProcSource>()));
        }

        public IHealEvent GiveHealing(HealInfo healInfo, GameObject sourceUser, GameObject sourceObject)
        {
            return GiveHealing(damageableEventPool.GetHeal(healInfo, this, sourceUser, sourceObject, new List<IProcSource>()));
        }

        public IHealEvent GiveHealing(HealInfo healInfo, GameObject sourceUser, GameObject sourceObject, List<IProcSource> procChain)
        {
            return GiveHealing(damageableEventPool.GetHeal(healInfo, this, sourceUser, sourceObject, procChain));
        }

        public IHealEvent GiveHealing(HealEvent HealEvent)
        {
            HealEvent.Execute();
            return HealEvent;
        }

        public void GiveShield(float shields, GameObject sourceUser, GameObject sourceObject)
        {
            ReceiveShield(shields);
        }

        public float CalculateDamage(float damage, float armorPenetration)
        {
            float damageReduction = CalculateDamageReduction(Armor.Value, armorPenetration);
            return damage * (1 - damageReduction) * DamageReceivedMultiplier.Value;
        }

        public float CalculateHealing(float healing)
        {
            return healing * HealingReceivedMultiplier.Value;
        }

        public void AddImmunitySource(ImmunitySourceID id)
        {
            immunitySources.Add(id);
        }

        public void RemoveImmunitySource(ImmunitySourceID id)
        {
            immunitySources.Remove(id);
        }

        public void Upgrade(int levels)
        {
            MaxHealth.Upgrade(levels);
            HealthRegen.Upgrade(levels);

            MaxShield.Upgrade(levels);
            ShieldRegen.Upgrade(levels);

            Armor.Upgrade(levels);

            DamageReceivedMultiplier.Upgrade(levels);
            HealingReceivedMultiplier.Upgrade(levels);
            ShieldReceivedMultiplier.Upgrade(levels);
        }

        private float CalculateDamage(DamageEvent damageEvent)
        {
            float damage = Mathf.Max(0f, (damageEvent.Damage + damageEvent.FlatAccumulator) * damageEvent.Multiplier.Value);
            return CalculateDamage(damage, damageEvent.ArmorPenetration);
        }

        private float CalculateHealing(HealEvent healingEvent)
        {
            float healing = Mathf.Max(0f, (healingEvent.Healing + healingEvent.FlatAccumulator) * healingEvent.Multiplier.Value);
            return CalculateHealing(healing);
        }

        private DamageTakenInfo TakeDamage(float damage, bool lethal, bool ignoresShield)
        {
            float shieldDamage;
            float healthDamage;

            if (!ignoresShield)
            {
                damage = Mathf.Min(CombinedHealth, damage);

                if (!lethal && damage >= CombinedHealth)
                {
                    damage *= 0.999f;
                }

                float overflow = GetOverflow(damage, Shield);

                shieldDamage = damage - overflow;
                healthDamage = overflow;

                Shield -= shieldDamage;
                Health -= healthDamage;
            }
            else
            {
                damage = Mathf.Min(Health, damage);

                if (!lethal && damage >= Health)
                {
                    damage *= 0.999f;
                }

                shieldDamage = 0f;
                healthDamage = damage;

                Health -= healthDamage;
            }

            if (damage > 0)
            {
                OnAnyHealthUpdate?.Invoke();
            }

            return new DamageTakenInfo(healthDamage, shieldDamage);
        }

        private float ReceiveHealing(float healing)
        {
            float healthHealed = Mathf.Min(MaxHealth.Value - Health, healing);
            Health += healthHealed;

            if (healthHealed > 0)
            {
                OnAnyHealthUpdate?.Invoke();
            }

            return healthHealed;
        }

        private float ReceiveShield(float shields)
        {
            float shieldGained = Mathf.Clamp(shields, 0f, MaxShield.Value - Shield);
            Shield += shieldGained;

            if (shieldGained > 0)
            {
                OnAnyHealthUpdate?.Invoke();
            }

            return shieldGained;
        }

        private float GetOverflow(float damage, float health)
        {
            return Mathf.Max(0f, damage - health);
        }

        private void Awake()
        {
            Health = MaxHealth.Value;
            Shield = MaxShield.Value;
            IsAlive = true;

            MarkedForDeath = false;
            MaxHealth.OnValueChanged += SyncHealth;
            MaxShield.OnValueChanged += SyncShield;
        }

        private void Update()
        {
            UpdateRegeneration();
        }

        private void OnDestroy()
        {
            OnDespawn?.Invoke(this);
        }

        private void SyncHealth(StatUpdate statUpdate)
        {
            float healthRatio = Mathf.Clamp01(Health / statUpdate.oldValue);
            float change = MaxHealth.Value - statUpdate.oldValue;

            if (change == 0f) return;

            if (change > 0f)
            {
                Health += change * healthRatio;
            }
            else if (change < 0f && _health > MaxHealth.Value)
            {
                _health = MaxHealth.Value;
            }

            OnAnyHealthUpdate?.Invoke();
        }

        private void SyncShield(StatUpdate statUpdate)
        {
            float change = MaxShield.Value - statUpdate.oldValue;

            if (change == 0f) return;

            OnAnyHealthUpdate?.Invoke();
        }

        private void UpdateRegeneration()
        {
            regenTimer += Time.deltaTime;

            if (regenTimer >= Settings.RegenInterval)
            {
                if (Health < MaxHealth.Value)
                {
                    Health += HealthRegen.Value * regenTimer;
                }
                else
                {
                    Shield += ShieldRegen.Value * regenTimer;
                }

                OnAnyHealthUpdate?.Invoke();
                regenTimer = 0f;
            }
        }

        private readonly struct DamageTakenInfo
        {
            public readonly float healthDamageTaken;
            public readonly float shieldDamageTaken;

            public DamageTakenInfo(float healthDamageTaken, float shieldDamageTaken)
            {
                this.healthDamageTaken = healthDamageTaken;
                this.shieldDamageTaken = shieldDamageTaken;
            }
        }
    }
}