using System;
using System.Collections.Generic;
using UnityEngine;
using VContainer;
using Zeke.Collections;
using Zeke.Stats;
using Zeke.UpgradeSystem;

namespace Zeke.DamageSystem
{
    public partial class Damageable : MonoBehaviour, IUpgradable
    {
        [field: Header("Global Settings")]
        [field: SerializeField] public DamageableSettings Settings { get; private set; }

        [field: Header("Stats")]
        [SerializeField] private Health health = new Health(
            new Stat(100f, 0f, 0f, float.PositiveInfinity),
            new Stat(0f, 0f, float.NegativeInfinity, float.PositiveInfinity),
            new Stat(1f, 0f, float.NegativeInfinity, float.PositiveInfinity));

        [field: SerializeField] public Stat Armor { get; private set; }
        [field: SerializeField] public Stat DamageReceivedMultiplier { get; private set; }

        [SerializeField] private HealthType shieldType;
        [SerializeField] private Dictionary<HealthType, Health> extraHealthTypes = new Dictionary<HealthType, Health>();

        public IReadOnlyDictionary<HealthType, Health> ExtraHealthTypes => extraHealthTypes;
        public IReadOnlyList<Health> ExtraHealthTypesList => extraHealthTypesList;

        public Health Health => health;

        //TODO: Remove these 3    ^      use health instead.
        public Stat MaxHealth => health.Max;
        public Stat HealthRegen => health.Regen;
        public Stat HealingReceivedMultiplier => health.HealingMultiplier;

        public Stat MaxShield => GetHealth(shieldType).Max;
        public Stat ShieldRegen => GetHealth(shieldType).Regen;

        public float Shield => GetHealth(shieldType).Current;

        public float CurrentHealth
        {
            get => health.Current;
            private set => health.Current = value;
        }

        //TODO: Dirty flag or precalculate?
        public float CombinedHealth
        {
            get
            {
                float current = health.Current;

                for (int i = 0; i < extraHealthTypesList.Count; i++)
                {
                    current += extraHealthTypesList[i].Current;
                }

                return current;
            }
        }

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
        public event Action<Health> OnHealthAdded;
        public event Action OnAnyHealthUpdate;

        public bool Immune => immunitySources.Count > 0;

        private readonly HashSet<ImmunitySourceID> immunitySources = new HashSet<ImmunitySourceID>();
        private readonly List<Health> extraHealthTypesList = new List<Health>();

        private float regenTimer = 0f;

        private DamageableEventPool damageableEventPool;

        public class ImmunitySourceID { }

        public Health GetHealth(HealthType type) => extraHealthTypes[type];

        public Health GetOrAddHealth(HealthType type)
        {
            if (!extraHealthTypes.TryGetValue(type, out Health extraHealth))
            {
                return AddHealth(type);
            }

            return extraHealth;
        }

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
            Armor.Upgrade(levels);
            DamageReceivedMultiplier.Upgrade(levels);

            for (int i = 0; i < extraHealthTypesList.Count; i++)
            {
                extraHealthTypesList[i].Upgrade(levels);
            }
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

        private void TakeDamage(float damage, bool lethal, List<DamageTakenInfo> output)
        {
            //TODO: Pass a list for whiteList / blackList health types or just make a trueDamage bool.

            float currentOverflow = Mathf.Min(CombinedHealth, damage);

            for (int i = 0; i < extraHealthTypesList.Count; i++)
            {
                Health extraHealth = extraHealthTypesList[i];

                float previousOverflow = currentOverflow;
                currentOverflow = GetOverflow(damage, extraHealth.Current);
                float damageTaken = previousOverflow - currentOverflow;

                if (damageTaken == 0f) continue;

                extraHealth.Current -= damageTaken;
                output.Add(new DamageTakenInfo(extraHealth, damageTaken));

                if (currentOverflow == 0f) return;
            }

            if (!lethal && currentOverflow >= health.Current)
            {
                currentOverflow *= 0.999f;
            }

            CurrentHealth -= currentOverflow;
            output.Add(new DamageTakenInfo(health, currentOverflow));

            if (damage > 0)
            {
                OnAnyHealthUpdate?.Invoke();
            }
        }

        private float ReceiveHealing(float healing)
        {
            float healthHealed = Mathf.Min(MaxHealth.Value - CurrentHealth, healing);
            CurrentHealth += healthHealed;

            if (healthHealed > 0)
            {
                OnAnyHealthUpdate?.Invoke();
            }

            return healthHealed;
        }

        private float GetOverflow(float damage, float health)
        {
            return Mathf.Max(0f, damage - health);
        }

        private void Awake()
        {
            CurrentHealth = MaxHealth.Value;
            IsAlive = true;

            MarkedForDeath = false;
            InitializeHealths();
        }

        private void Update()
        {
            UpdateRegeneration();
        }

        private void OnDestroy()
        {
            OnDespawn?.Invoke(this);
        }

        private void InitializeHealths()
        {
            health.Initialize(Settings.Health, this, 1f);

            foreach (KeyValuePair<HealthType, Health> kvp in extraHealthTypes)
            {
                Health extraHealth = kvp.Value;
                extraHealthTypesList.Add(extraHealth);
                extraHealth.Initialize(kvp.Key, this, 1f);
            }

            SortExtraHealthsByPriority();
        }

        private Health AddHealth(HealthType type)
        {
            Health extraHealth = Health.Default;
            extraHealth.Initialize(type, this, 1f);
            extraHealthTypes.Add(type, extraHealth);
            extraHealthTypesList.Add(extraHealth);
            SortExtraHealthsByPriority();
            OnHealthAdded?.Invoke(extraHealth);
            return extraHealth;
        }

        private void SortExtraHealthsByPriority()
        {
            extraHealthTypesList.Sort((a, b) => b.Type.DamagePriority.CompareTo(a.Type.DamagePriority));
        }

        private void UpdateRegeneration()
        {
            regenTimer += Time.deltaTime;

            if (regenTimer >= Settings.RegenInterval)
            {
                bool updatedHealth = false;

                for (int i = 0; i < extraHealthTypesList.Count; i++)
                {
                    if (extraHealthTypesList[i].UpdateRegen(regenTimer))
                    {
                        updatedHealth = true;
                    }
                }

                if (updatedHealth)
                {
                    OnAnyHealthUpdate?.Invoke();
                }

                regenTimer = 0f;
            }
        }
    }

    public readonly struct DamageTakenInfo
    {
        public readonly Health health;
        public readonly float damage;

        public DamageTakenInfo(Health health, float damageTaken)
        {
            this.health = health;
            this.damage = damageTaken;
        }
    }
}