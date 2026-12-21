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
                float current = 0f;

                for (int i = 0; i < healthLayers.Count; i++)
                {
                    current += healthLayers[i].Current;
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

                    for (int i = 0; i < healthLayers.Count; i++)
                    {
                        maxCombinedHealth += healthLayers[i].Max.Value;
                    }

                    maxCombinedHealthDirty = false;
                }

                return maxCombinedHealth;
            }
        }

        public bool IsAlive { get; internal set; }
        public bool MarkedForDeath { get; internal set; }

        /// <summary> Called when hit, before any condition. </summary>
        public readonly OrderedAction<DamageEvent> onDamageEvent = new OrderedAction<DamageEvent>();
        /// <summary> Called when healed, before any condition. </summary>
        public readonly OrderedAction<HealEvent> onHealEvent = new OrderedAction<HealEvent>();

        public readonly OrderedAction<IDealDamageEvent> onPreTakeDamage = new OrderedAction<IDealDamageEvent>();
        public readonly OrderedAction<IDealtDamageEvent> onPostTakeDamage = new OrderedAction<IDealtDamageEvent>();
        public readonly OrderedAction<IHealHealthEvent> onPreReceiveHealth = new OrderedAction<IHealHealthEvent>();
        public readonly OrderedAction<IHealedHealthEvent> onPostReceiveHealth = new OrderedAction<IHealedHealthEvent>();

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
        private float maxCombinedHealth = 0f;

        public class ImmunitySourceID { }

        public bool TryGetHealthLayer(HealthType type, out HealthLayer targetHealth)
        {
            return layers.TryGetValue(type, out targetHealth);
        }

        public HealthLayer GetOrAddHealthLayer(HealthType type)
        {
            if (!layers.TryGetValue(type, out HealthLayer existing))
            {
                return AddHealth(type, HealthLayer.Default);
            }

            return existing;
        }

        public HealthLayer GetOrAddHealthLayerWithValues(HealthType type, HealthLayer extraHealth)
        {
            return GetOrAddHealthLayerWithValues(type, extraHealth, false);
        }

        public HealthLayer GetOrAddHealthLayerWithValues(HealthType type, HealthLayer extraHealth, bool combineValues)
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
            => DealDamage(damageableEventPool.GetDamage(damageInfo, this, null, null, null));

        public IDamageEventResult DealDamage(DamageInfo damageInfo, GameObject sourceUser, GameObject sourceObject)
            => DealDamage(damageableEventPool.GetDamage(damageInfo, this, sourceUser, sourceObject, null));

        public IDamageEventResult DealDamage(DamageInfo damageInfo, GameObject sourceUser, GameObject sourceObject, IReadOnlyList<IProcSource> procChain)
            => DealDamage(damageableEventPool.GetDamage(damageInfo, this, sourceUser, sourceObject, procChain));

        public IDamageEventResult DealDamage(DamageEvent damageEvent)
        {
            damageEvent.Execute();
            return damageEvent;
        }

        public IHealEventResult GiveHealing(HealInfo healInfo) 
            => GiveHealing(damageableEventPool.GetHeal(healInfo, this, null, null, null));

        public IHealEventResult GiveHealing(HealInfo healInfo, GameObject sourceUser, GameObject sourceObject) 
            => GiveHealing(damageableEventPool.GetHeal(healInfo, this, sourceUser, sourceObject, null));

        public IHealEventResult GiveHealing(HealInfo healInfo, GameObject sourceUser, GameObject sourceObject, List<IProcSource> procChain)
            => GiveHealing(damageableEventPool.GetHeal(healInfo, this, sourceUser, sourceObject, procChain));

        public IHealEventResult GiveHealing(HealEvent HealEvent)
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

            for (int i = 0; i < healthLayers.Count; i++)
            {
                healthLayers[i].Upgrade(levels);
            }
        }

        public float CalculateDamage(DamageEvent damageEvent)
        {
            float damage = Mathf.Max(0f, (damageEvent.Damage + damageEvent.FlatAccumulator) * damageEvent.Multiplier.Value);
            return CalculateDamage(damage, damageEvent.ArmorPenetration);
        }

        public float CalculateHealing(HealEvent healingEvent)
        {
            float healing = Mathf.Max(0f, (healingEvent.Healing + healingEvent.FlatAccumulator) * healingEvent.Multiplier.Value);
            return CalculateHealing(healing);
        }

        /// <summary>Called by DamageEvent.</summary>
        internal void TakeDamage(float damage, bool lethal, List<DamageTakenInfo> output)
        {
            //TODO: HealthType Target or true damage bool

            if (damage <= 0f) return;

            float remainingDamage = Mathf.Min(CombinedHealth, damage);

            for (int i = 0; i < healthLayers.Count; i++)
            {
                if (remainingDamage <= 0f) break;

                HealthLayer layer = healthLayers[i];
                float damageTaken = Mathf.Min(remainingDamage, layer.Current);

                if (!lethal && layer == health && damageTaken >= layer.Current)
                {
                    damageTaken = Mathf.Max(0f, layer.Current - 0.01f);
                }

                if (damageTaken <= 0f) continue;

                layer.Current -= damageTaken;
                remainingDamage -= damageTaken;

                bool wasEmptied = layer.Current <= 0f;
                output.Add(new DamageTakenInfo(layer, damageTaken, wasEmptied));
            }

            NotifyHealthUpdate();
        }

        /// <summary>Called by HealEvent.</summary>
        internal void ReceiveHealing(float healing, List<HealthHealedInfo> output)
        {
            if (healing <= 0f) return;

            float remainingBaseHealing = healing;

            for (int i = 0; i < healthLayers.Count; i++)
            {
                if (remainingBaseHealing <= 0f) break;
                remainingBaseHealing -= ApplyHealingToLayer(healthLayers[i], remainingBaseHealing, output);
            }

            NotifyHealthUpdate();
        }

        internal void ReceiveHealing(float healing, List<HealthHealedInfo> output, HealthType healthType)
        {
            if (healing <= 0f || !TryGetHealthLayer(healthType, out HealthLayer targetHealth)) return;

            if (ApplyHealingToLayer(targetHealth, healing, output) > 0f)
            {
                NotifyHealthUpdate();
            }
        }

        private float ApplyHealingToLayer(HealthLayer layer, float baseHealing, List<HealthHealedInfo> output)
        {
            float multiplier = layer.HealingMultiplier.Value;
            if (multiplier <= 0f) return 0f;

            float missingHealth = layer.Max.Value - layer.Current;
            if (missingHealth <= 0f) return 0f;

            float actualHealed = Mathf.Min(baseHealing * multiplier, missingHealth);
            layer.Current += actualHealed;
            output.Add(new HealthHealedInfo(layer, actualHealed));

            return actualHealed / multiplier;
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

        private void NotifyHealthUpdate(StatUpdate _) => OnAnyHealthUpdate?.Invoke();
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