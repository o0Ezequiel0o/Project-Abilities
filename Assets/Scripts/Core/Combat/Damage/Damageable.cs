using System;
using System.Collections.Generic;
using UnityEngine;
using VContainer;
using Zeke.Collections;
using Zeke.Stats;
using Zeke.UpgradeSystem;

namespace Zeke.DamageSystem
{
    public class Damageable : MonoBehaviour, IUpgradable
    {
        [field: Header("Global Settings")]
        [field: SerializeField] public DamageableSettings Settings { get; private set; }

        [field: Header("Stats")]
        [SerializeField]
        private HealthLayer health = new HealthLayer(
            new Stat(100f, 0f, 0f, float.PositiveInfinity),
            new Stat(0f, 0f, float.NegativeInfinity, float.PositiveInfinity),
            new Stat(1f, 0f, float.NegativeInfinity, float.PositiveInfinity));

        [SerializeField] private Dictionary<HealthType, HealthLayer> layers = new Dictionary<HealthType, HealthLayer>();

        [field: SerializeField] public Stat Armor { get; private set; }
        [field: SerializeField] public Stat DamageReceivedMultiplier { get; private set; }
        [field: SerializeField] public Stat HealingReceivedMultiplier { get; private set; }

        public IReadOnlyList<HealthLayer> HealthLayers => healthLayers;

        public HealthLayer Health => health;

        public float CurrentHealth
        {
            get => health.Current;
            private set => health.Current = value;
        }

        public float CombinedHealth
        {
            get
            {
                field = 0f;

                for (int i = 0; i < healthLayers.Count; i++)
                {
                    field += healthLayers[i].Current;
                }

                return field;
            }
        }

        public float MaxCombinedHealth
        {
            get
            {
                if (maxCombinedHealthDirty)
                {
                    field = 0f;

                    for (int i = 0; i < healthLayers.Count; i++)
                    {
                        field += healthLayers[i].Max.Value;
                    }

                    maxCombinedHealthDirty = false;
                }

                return field;
            }
        }

        public bool IsAlive { get; internal set; }
        public bool MarkedForDeath { get; internal set; }

        /// <summary> Called when hit, before any condition. </summary>
        public readonly OrderedAction<DamageEvent> onDamageEvent = new OrderedAction<DamageEvent>();
        /// <summary> Called when healed, before any condition. </summary>
        public readonly OrderedAction<HealEvent> onHealEvent = new OrderedAction<HealEvent>();

        public readonly OrderedAction<IPreDealDamageEvent> onPreTakeDamage = new OrderedAction<IPreDealDamageEvent>();
        public readonly OrderedAction<IPostDealDamageEvent> onPostTakeDamage = new OrderedAction<IPostDealDamageEvent>();
        public readonly OrderedAction<IPreHealHealthEvent> onPreReceiveHealth = new OrderedAction<IPreHealHealthEvent>();
        public readonly OrderedAction<IPostHealHealthEvent> onPostReceiveHealth = new OrderedAction<IPostHealHealthEvent>();

        public readonly OrderedAction<IHitDamageEvent> onHitTaken = new OrderedAction<IHitDamageEvent>();
        public readonly OrderedAction<IHitHealEvent> onHealHitTaken = new OrderedAction<IHitHealEvent>();

        public readonly OrderedAction<IKillEvent> onDeath = new OrderedAction<IKillEvent>();

        public event Action<Damageable> OnDespawn;
        public event Action<HealthLayer> OnHealthAdded;
        public event Action OnAnyHealthUpdate;

        public bool Immune => immunitySources.Count > 0;

        private readonly HashSet<ImmunitySourceID> immunitySources = new HashSet<ImmunitySourceID>();
        private readonly List<HealthLayer> healthLayers = new List<HealthLayer>();

        private float regenTimer = 0f;

        private DamageableEventPool damageableEventPool;

        private bool maxCombinedHealthDirty = true;

        public class ImmunitySourceID { }

        public bool TryGetLayer(HealthType type, out HealthLayer targetHealth)
        {
            return layers.TryGetValue(type, out targetHealth);
        }

        public HealthLayer GetOrAddLayer(HealthType type)
        {
            if (!layers.TryGetValue(type, out HealthLayer existing))
            {
                return AddHealth(type, HealthLayer.Default);
            }

            return existing;
        }

        public HealthLayer GetOrAddLayerWithValues(HealthType type, HealthLayer extraHealth)
        {
            return GetOrAddLayerWithValues(type, extraHealth, false);
        }

        public HealthLayer GetOrAddLayerWithValues(HealthType type, HealthLayer extraHealth, bool combineValues)
        {
            if (!layers.TryGetValue(type, out HealthLayer existing))
            {
                existing = new HealthLayer(extraHealth);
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

        public IDamageEventResult DealDamage(DamageInfo damageInfo)
            => DealDamage(damageableEventPool.GetDamage(damageInfo, this, DamageableEventSource.None, null));

        public IDamageEventResult DealDamage(DamageInfo damageInfo, DamageableEventSource source)
            => DealDamage(damageableEventPool.GetDamage(damageInfo, this, source, null));

        public IDamageEventResult DealDamage(DamageInfo damageInfo, DamageableEventSource source, IReadOnlyList<IProcSource> procChain)
            => DealDamage(damageableEventPool.GetDamage(damageInfo, this, source, procChain));

        public IDamageEventResult DealDamage(DamageEvent damageEvent)
        {
            damageEvent.Execute();
            return damageEvent;
        }

        public IHealEventResult GiveHealing(HealInfo healInfo) 
            => GiveHealing(damageableEventPool.GetHeal(healInfo, this, DamageableEventSource.None, null));

        public IHealEventResult GiveHealing(HealInfo healInfo, DamageableEventSource source) 
            => GiveHealing(damageableEventPool.GetHeal(healInfo, this, source, null));

        public IHealEventResult GiveHealing(HealInfo healInfo, DamageableEventSource source, List<IProcSource> procChain)
            => GiveHealing(damageableEventPool.GetHeal(healInfo, this, source, procChain));

        public IHealEventResult GiveHealing(HealEvent HealEvent)
        {
            HealEvent.Execute();
            return HealEvent;
        }

        public float CalculateDamage(float damage, float armorPenetration)
        {
            float damageReduction = CalculateDamageReduction(Armor.Value, armorPenetration);
            return damage * (1f - damageReduction) * DamageReceivedMultiplier.Value;
        }

        public float CalculateHealing(float healing)
        {
            return healing * HealingReceivedMultiplier.Value;
        }

        public void AddImmunitySource(ImmunitySourceID id) => immunitySources.Add(id);
        public void RemoveImmunitySource(ImmunitySourceID id) => immunitySources.Remove(id);

        void IUpgradable.Upgrade(int levels)
        {
            Armor.Upgrade(levels);
            DamageReceivedMultiplier.Upgrade(levels);
            HealingReceivedMultiplier.Upgrade(levels);

            for (int i = 0; i < healthLayers.Count; i++)
            {
                IUpgradable upgradable = healthLayers[i];
                upgradable.Upgrade(levels);
            }
        }

        /// <summary>Called by DamageEvent.</summary>
        internal void TakeDamage(float damage, bool lethal, List<DamageTakenInfo> output)
        {
            if (damage <= 0f) return;

            float remainingDamage = damage;
            bool dealtAnyDamage = false;

            for (int i = 0; i < healthLayers.Count; i++)
            {
                if (remainingDamage <= 0f) break;

                HealthLayer layer = healthLayers[i];
                bool lethalForLayer = lethal || layer != health;

                float damageTaken = layer.TakeDamage(remainingDamage, lethalForLayer, out bool emptied);

                if (damageTaken <= 0f) continue;

                remainingDamage -= damageTaken;
                dealtAnyDamage = true;

                output.Add(new DamageTakenInfo(layer, damageTaken, emptied));
            }

            if (dealtAnyDamage)
            {
                NotifyHealthUpdate();
            }
        }

        /// <summary>Called by HealEvent.</summary>
        internal void ReceiveHealing(float healing, List<HealthHealedInfo> output, HealthType healthType)
        {
            if (healing <= 0f || !TryGetLayer(healthType, out HealthLayer targetHealth)) return;

            float healed = targetHealth.ReceiveHealing(healing);

            if (healed > 0f)
            {
                output.Add(new HealthHealedInfo(targetHealth, healed));
                NotifyHealthUpdate();
            }
        }

        private void Awake()
        {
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
            for (int i = 0; i < healthLayers.Count; i++)
            {
                UnhookHealthToEvents(healthLayers[i]);
            }

            OnDespawn?.Invoke(this);
        }

        private void InitializeHealths()
        {
            layers[Settings.Health] = health;

            foreach (KeyValuePair<HealthType, HealthLayer> kvp in layers)
            {
                HealthLayer layer = kvp.Value;
                healthLayers.Add(layer);
                layer.Initialize(kvp.Key, this, 1f);
                HookHealthToEvents(layer);
            }

            SortHealthsByPriority();
            FlagMaxCombinedValueDirty();
            NotifyHealthUpdate();
        }

        private HealthLayer AddHealth(HealthType type, HealthLayer newHealth)
        {
            newHealth.Initialize(type, this, 1f);
            layers.Add(type, newHealth);
            healthLayers.Add(newHealth);
            SortHealthsByPriority();

            HookHealthToEvents(newHealth);
            FlagMaxCombinedValueDirty();

            OnHealthAdded?.Invoke(newHealth);
            NotifyHealthUpdate();
            return newHealth;
        }

        private void NotifyHealthUpdate(StatUpdate _) => NotifyHealthUpdate();
        private void NotifyHealthUpdate() => OnAnyHealthUpdate?.Invoke();

        private void FlagMaxCombinedValueDirty(StatUpdate _) => FlagMaxCombinedValueDirty();
        private void FlagMaxCombinedValueDirty() => maxCombinedHealthDirty = true;

        private void HookHealthToEvents(HealthLayer targetHealth)
        {
            targetHealth.Max.OnValueChanged += NotifyHealthUpdate;
            targetHealth.Max.OnValueChanged += FlagMaxCombinedValueDirty;
        }

        private void UnhookHealthToEvents(HealthLayer targetHealth)
        {
            targetHealth.Max.OnValueChanged -= NotifyHealthUpdate;
            targetHealth.Max.OnValueChanged -= FlagMaxCombinedValueDirty;
        }

        private void SortHealthsByPriority()
        {
            healthLayers.Sort((a, b) => b.Type.DamagePriority.CompareTo(a.Type.DamagePriority));
        }

        private void UpdateRegeneration()
        {
            regenTimer += Time.deltaTime;

            if (regenTimer >= Settings.RegenInterval)
            {
                bool updatedHealth = false;

                for (int i = 0; i < healthLayers.Count; i++)
                {
                    if (healthLayers[i].UpdateRegen(regenTimer))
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
}