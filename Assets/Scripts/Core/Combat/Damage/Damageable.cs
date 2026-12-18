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
        [field: SerializeField] public Stat HealingReceivedMultiplier { get; private set; }

        [SerializeField] private Dictionary<HealthType, Health> extraHealthTypes = new Dictionary<HealthType, Health>();

        public IReadOnlyDictionary<HealthType, Health> ExtraHealthTypes => extraHealthTypes;
        public IReadOnlyList<Health> ExtraHealthTypesList => extraHealthTypesList;

        public Health Health => health;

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

        public float MaxCombinedHealth
        {
            get
            {
                if (maxCombinedHealthDirty)
                {
                    maxCombinedHealth = 0f;

                    for (int i = 0; i < extraHealthTypesList.Count; i++)
                    {
                        maxCombinedHealth += extraHealthTypesList[i].Max.Value;
                    }
                }

                return maxCombinedHealth;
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

        private bool combinedHealthDirty = false;
        private bool maxCombinedHealthDirty = false;

        private float combinedHealth = 0f;
        private float maxCombinedHealth = 0f;

        public class ImmunitySourceID { }

        public bool TryGetHealth(HealthType type, out Health health)
        {
            if (type == Settings.Health)
            {
                health = this.health;
                return true;
            }

            return extraHealthTypes.TryGetValue(type, out health);
        }

        public Health GetOrAddHealth(HealthType type)
        {
            if (!extraHealthTypes.TryGetValue(type, out Health existing))
            {
                return AddHealth(type, Health.Default);
            }

            return existing;
        }

        public Health GetOrAddHealthWithValues(HealthType type, Health extraHealth)
        {
            return GetOrAddHealthWithValues(type, extraHealth, false);
        }

        public Health GetOrAddHealthWithValues(HealthType type, Health extraHealth, bool combineValues)
        {
            if (!extraHealthTypes.TryGetValue(type, out Health existing))
            {
                existing = new Health(extraHealth);
                return AddHealth(type, existing);
            }
            else if (combineValues)
            {
                existing.Add(extraHealth);
            }

            return existing;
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
            //TODO: HealthType Target or true damage bool

            if (damage <= 0f) return;

            float remainingDamage = Mathf.Min(CombinedHealth, damage);

            for (int i = 0; i < extraHealthTypesList.Count; i++)
            {
                if (remainingDamage <= 0f) break;

                Health extraHealth = extraHealthTypesList[i];
                float damageTaken = Mathf.Min(remainingDamage, extraHealth.Current);

                if (damageTaken <= 0f) continue;

                extraHealth.Current -= damageTaken;
                remainingDamage -= damageTaken;

                bool wasEmptied = extraHealth.Current <= 0f;
                output.Add(new DamageTakenInfo(extraHealth, damageTaken, wasEmptied));
            }

            if (remainingDamage > 0f)
            {
                if (!lethal && remainingDamage >= CurrentHealth)
                {
                    remainingDamage = Mathf.Max(0f, CurrentHealth - 0.01f);
                }

                if (remainingDamage > 0f)
                {
                    CurrentHealth -= remainingDamage;

                    bool wasEmptied = CurrentHealth <= 0f;
                    output.Add(new DamageTakenInfo(health, remainingDamage, wasEmptied));
                }
            }

            NotifyHealthUpdate();
        }

        private void ReceiveHealing(float healing, List<HealthHealedInfo> output)
        {
            if (healing <= 0f) return;

            float remainingBaseHealing = healing;

            for (int i = 0; i < extraHealthTypesList.Count; i++)
            {
                if (remainingBaseHealing <= 0f) break;

                Health extraHealth = extraHealthTypesList[i];
                float multiplier = extraHealth.HealingMultiplier.Value;

                if (multiplier <= 0f) continue;

                float missingHealth = extraHealth.Max.Value - extraHealth.Current;
                if (missingHealth <= 0f) continue;

                float potentialScaledHealing = remainingBaseHealing * multiplier;
                float actualHealed = Mathf.Min(potentialScaledHealing, missingHealth);

                extraHealth.Current += actualHealed;
                output.Add(new HealthHealedInfo(extraHealth, actualHealed));

                remainingBaseHealing -= actualHealed / multiplier;
            }

            if (remainingBaseHealing > 0f)
            {
                float multiplier = health.HealingMultiplier.Value;
                float missingHealth = health.Max.Value - CurrentHealth;

                if (multiplier > 0f && missingHealth > 0f)
                {
                    float actualHealed = Mathf.Min(remainingBaseHealing * multiplier, missingHealth);
                    CurrentHealth += actualHealed;
                    output.Add(new HealthHealedInfo(health, actualHealed));
                }
            }

            NotifyHealthUpdate();
        }

        private void ReceiveHealing(float healing, List<HealthHealedInfo> output, HealthType healthType)
        {
            if (healing <= 0f || !TryGetHealth(healthType, out Health targetHealth)) return;

            float multiplier = targetHealth.HealingMultiplier.Value;
            if (multiplier <= 0f) return;

            float missingHealth = targetHealth.Max.Value - targetHealth.Current;
            if (missingHealth <= 0f) return;

            float actualHealed = Mathf.Min(healing * multiplier, missingHealth);
            targetHealth.Current += actualHealed;

            output.Add(new HealthHealedInfo(targetHealth, actualHealed));
            NotifyHealthUpdate();
        }

        private void Awake()
        {
            CurrentHealth = health.Max.Value;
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
            UnhookHealthToEvents(health);

            for (int i = 0; i < extraHealthTypesList.Count; i++)
            {
                Health extraHealth = extraHealthTypesList[i];
                UnhookHealthToEvents(extraHealth);
            }

            OnDespawn?.Invoke(this);
        }

        private void InitializeHealths()
        {
            health.Initialize(Settings.Health, this, 1f);
            HookHealthToEvents(health);

            foreach (KeyValuePair<HealthType, Health> kvp in extraHealthTypes)
            {
                Health extraHealth = kvp.Value;
                extraHealthTypesList.Add(extraHealth);
                extraHealth.Initialize(kvp.Key, this, 1f);
                HookHealthToEvents(extraHealth);
            }

            SortExtraHealthsByPriority();
            FlagMaxCombinedValueDirty();
            NotifyHealthUpdate();
        }

        private Health AddHealth(HealthType type, Health extraHealth)
        {
            extraHealth.Initialize(type, this, 1f);
            extraHealthTypes.Add(type, extraHealth);
            extraHealthTypesList.Add(extraHealth);
            SortExtraHealthsByPriority();
            OnHealthAdded?.Invoke(extraHealth);
            HookHealthToEvents(extraHealth);
            FlagMaxCombinedValueDirty();
            return extraHealth;
        }

        private void NotifyHealthUpdate(Stat.StatUpdate _) => OnAnyHealthUpdate?.Invoke();
        private void NotifyHealthUpdate() => OnAnyHealthUpdate?.Invoke();

        private void FlagMaxCombinedValueDirty(Stat.StatUpdate _) => FlagMaxCombinedValueDirty();
        private void FlagMaxCombinedValueDirty() => maxCombinedHealthDirty = true;

        private void HookHealthToEvents(Health health)
        {
            health.Max.OnValueChanged += NotifyHealthUpdate;
            health.Max.OnValueChanged += FlagMaxCombinedValueDirty;
        }

        private void UnhookHealthToEvents(Health health)
        {
            health.Max.OnValueChanged -= NotifyHealthUpdate;
            health.Max.OnValueChanged -= FlagMaxCombinedValueDirty;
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
                    NotifyHealthUpdate();
                }

                regenTimer = 0f;
            }
        }
    }

    public readonly struct DamageTakenInfo
    {
        public readonly Health health;
        public readonly float damage;
        public readonly bool emptied;

        public DamageTakenInfo(Health health, float damage, bool emptied)
        {
            this.health = health;
            this.damage = damage;
            this.emptied = emptied;
        }
    }

    public readonly struct HealthHealedInfo
    {
        public readonly Health health;
        public readonly float healed;

        public HealthHealedInfo(Health health, float healed)
        {
            this.health = health;
            this.healed = healed;
        }
    }
}